// Run against an isolated site with existing local accounts. Credentials stay in memory.
// SLCG_LOGIN_TEST_ACCOUNT: JSON { Login, Password }; LOGIN_TEST_URL: local site URL.
const assert = require('node:assert/strict');
const { chromium } = require(process.env.PLAYWRIGHT_MODULE || 'playwright');

(async () => {
    const unavailable = process.argv.includes('--database-unavailable');
    const account = JSON.parse(process.env.SLCG_LOGIN_TEST_ACCOUNT || '{}');
    if (!unavailable) assert.ok(account.Login && account.Password, 'An existing local test account is required.');
    const origin = process.env.LOGIN_TEST_URL || 'http://localhost:13068';
    const browser = await chromium.launch({ headless: true, channel: 'msedge' });
    try {
        const context = await browser.newContext();
        const page = await context.newPage();
        const errors = [];
        page.on('pageerror', error => errors.push(error.message));
        const anonymous = await context.request.get(origin + '/SessionDetails.ashx?part=station');
        assert.equal(anonymous.status(), 403, 'Session details require authentication.');
        const protectedPage = await page.goto(origin + '/Home.aspx');
        assert.equal(protectedPage.status(), 200);
        assert.ok(page.url().endsWith('/UserLogin.aspx'), 'Anonymous dashboard access redirects to sign-in.');

        await page.locator('#TextBox1').fill('missing-login-test');
        await page.locator('#TextBox2').fill('invalid-password-test');
        await page.getByRole('button', { name: 'Sign In', exact: true }).click();
        await page.locator('#lblLoginError').waitFor();
        if (unavailable) {
            assert.match(await page.locator('#lblLoginError').innerText(), /Cannot connect to the account database/);
            assert.equal((await context.request.get(origin + '/SessionDetails.ashx?part=station')).status(), 403);
            console.log('PASS: An unavailable account database gives a clear connection error and no authenticated session.');
            return;
        }
        assert.match(await page.locator('#lblLoginError').innerText(), /Invalid login ID or password/);
        assert.equal((await context.request.get(origin + '/SessionDetails.ashx?part=station')).status(), 403,
            'Rejected credentials do not create an authenticated session.');

        // Hold both optional requests open: the dashboard must still render immediately.
        let releaseDetails;
        const detailsGate = new Promise(resolve => { releaseDetails = resolve; });
        await page.route('**/SessionDetails.ashx?*', async route => {
            await detailsGate;
            await route.abort();
        });
        await page.locator('#TextBox1').fill(account.Login);
        await page.locator('#TextBox2').fill(account.Password);
        const started = performance.now();
        await Promise.all([
            page.waitForURL('**/Home.aspx', { waitUntil: 'domcontentloaded' }),
            page.getByRole('button', { name: 'Sign In', exact: true }).click()
        ]);
        await page.locator('[data-session-station]').waitFor();
        const elapsed = performance.now() - started;
        assert.ok(elapsed < 5000, 'Sign-in and dashboard rendering should finish within five seconds on the local test site.');
        assert.equal(await page.locator('[data-session-station]').innerText(), 'Loading...');
        console.log('PASS: Valid credentials open the dashboard in ' + Math.round(elapsed) + ' ms with optional requests held open.');
        releaseDetails();
        await page.waitForFunction(() => document.querySelector('[data-session-station]').textContent === 'Unavailable');
        assert.equal(await page.locator('[data-session-base]').innerText(), 'Unavailable');
        if (await page.locator('[data-pending-count]').count()) {
            await page.waitForFunction(() => [...document.querySelectorAll('[data-pending-count]')]
                .every(element => element.textContent === 'Unavailable'));
        }
        await page.unroute('**/SessionDetails.ashx?*');

        // A slow server-side station query must not hold the session write lock.
        const stationRequest = context.request.get(origin + '/SessionDetails.ashx?part=station');
        await page.waitForTimeout(300);
        const navigationStarted = performance.now();
        const home = await context.request.get(origin + '/Home.aspx');
        assert.equal(home.status(), 200);
        assert.ok(performance.now() - navigationStarted < 3000, 'Optional details must not block concurrent navigation.');
        const station = await stationRequest;
        assert.equal(station.status(), 200);
        assert.equal((await station.json()).Available, false, 'The staged unavailable HR database is reported honestly.');

        const notifications = await context.request.get(origin + '/SessionDetails.ashx?part=notifications');
        assert.equal(notifications.status(), 200);
        const summaries = await notifications.json();
        assert.equal(summaries.Registrations.Available, true, 'Registration notifications still load from the account database.');
        assert.equal(summaries.Passwords.Available, true, 'Password notifications still load from the account database.');
        assert.equal(summaries.Bills.Available, false, 'An unavailable bills database does not break other notifications.');
        assert.equal((await context.request.post(origin + '/SessionDetails.ashx?part=station')).status(), 405);
        assert.equal((await context.request.get(origin + '/SessionDetails.ashx?part=unknown')).status(), 400);

        // Malicious database text must never become markup in the user strip or previews.
        const payload = '<img src=x onerror="window.summaryInjected=true">';
        await page.route('**/SessionDetails.ashx?*', async route => {
            const station = route.request().url().includes('part=station');
            const body = station ? { Available: true, Station: payload, Base: 'Test base' } : {
                Registrations: { Available: true, Count: 4, Names: [payload, 'Second request', 'Third request'] },
                Passwords: { Available: true, Count: 0, Names: [] },
                Bills: { Available: false, Count: 0, Names: [] }
            };
            await route.fulfill({ contentType: 'application/json', body: JSON.stringify(body) });
        });
        await page.goto(origin + '/Home.aspx');
        await page.waitForFunction(text => document.querySelector('[data-session-station]').textContent === text, payload);
        assert.equal(await page.locator('[data-session-station] img').count(), 0);
        await page.waitForFunction(() => document.querySelector('[data-pending-count="Registrations"]').textContent === '4 Pending');
        assert.equal(await page.locator('[data-pending-preview="Registrations"] img').count(), 0);
        assert.equal(await page.locator('[data-pending-total]').textContent(), '4+');
        assert.equal(await page.evaluate(() => window.summaryInjected), undefined);
        assert.deepEqual(errors, [], 'Sign-in and deferred details have no browser script errors.');
        console.log('PASS: Rejected credentials, protected endpoints, unavailable databases, concurrent navigation, notifications and text escaping.');
    } finally {
        await browser.close();
    }
})().catch(() => {
    // Avoid printing account data if a browser assertion includes a page snapshot.
    console.error('Login regression checks failed. Inspect the local test site and assertions in tests/login-browser.cjs.');
    process.exitCode = 1;
});
