<%@ Page Title="Print SLCG ID - SLCG" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SLCG_Print_ID.aspx.cs" Inherits="CG_Dashboard.SLCG_Print_ID" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style id="slcgPrintStyles">
        .print-panel {
            border-radius: 14px;
            border: 1px solid #d6e2ec;
            box-shadow: 0 8px 24px rgba(13, 59, 86, 0.07);
            background: #ffffff;
            overflow: hidden;
        }
        .print-panel-header {
            background: linear-gradient(135deg, #0b3954 0%, #145b82 100%);
            color: #ffffff;
            padding: 1.1rem 1.5rem;
        }
        .print-panel .form-control {
            width: 100% !important;
            max-width: 100% !important;
            height: 42px;
            border-radius: 8px;
            border: 1px solid #cbd8e3;
            font-size: 0.92rem;
        }
        .table-clean th {
            font-size: 0.74rem;
            text-transform: uppercase;
            letter-spacing: 0.04em;
            color: #4f677a;
            background: #f5f8fb;
            border-top: none;
            white-space: nowrap;
        }
        .table-clean td {
            vertical-align: middle;
            font-size: 0.87rem;
        }
        .modal-backdrop-custom {
            position: fixed;
            inset: 0;
            background: rgba(11, 35, 54, 0.58);
            z-index: 1050;
            display: none;
            align-items: center;
            justify-content: center;
            padding: 1rem;
            overflow-y: auto;
        }
        .modal-box-lg {
            width: 100%;
            max-width: 860px;
            background: #ffffff;
            border-radius: 14px;
            border: 1px solid #d6e2ec;
            box-shadow: 0 18px 44px rgba(11, 35, 54, 0.3);
            overflow: hidden;
            max-height: 94vh;
            overflow-y: auto;
        }
        .detail-label {
            font-size: 0.74rem;
            text-transform: uppercase;
            letter-spacing: 0.04em;
            color: #6c8294;
            font-weight: 700;
            margin-bottom: 0.15rem;
        }
        .detail-value {
            font-size: 0.92rem;
            font-weight: 600;
            color: #142a3a;
            margin-bottom: 0.8rem;
        }

        /* Exact 8.5 cm x 6.0 cm Sri Lanka Coast Guard Identity Card */
        .id-card-stage {
            display: flex;
            flex-wrap: wrap;
            gap: 1.5rem;
            justify-content: center;
            padding: 0.5rem 0;
        }
        .id-card-wrap-label {
            font-size: 0.75rem;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.06em;
            color: #4f677a;
            text-align: center;
            margin-bottom: 0.35rem;
        }
        .slcg-card-exact {
            width: 8.5cm;
            height: 6cm;
            background: #f5f2e9;
            border: 0.35mm solid #8c96a0;
            box-sizing: border-box;
            padding: 2.4mm 3mm 2mm;
            position: relative;
            font-family: Arial, 'Noto Sans Sinhala', sans-serif;
            color: #111827;
            overflow: hidden;
            box-shadow: 0 8px 20px rgba(11, 57, 84, 0.16);
        }
        .slcg-front-header {
            display: flex;
            align-items: flex-start;
            justify-content: space-between;
            margin-bottom: 1.6mm;
        }
        .slcg-crest {
            width: 9.5mm;
            height: 9.5mm;
            object-fit: contain;
            flex-shrink: 0;
        }
        .slcg-front-title {
            text-align: center;
            color: #174c8f;
            line-height: 1.15;
            flex: 1;
            padding: 0 1mm;
        }
        .slcg-front-title .si {
            font-size: 7pt;
            font-weight: 700;
        }
        .slcg-front-title .en {
            font-size: 7.4pt;
            font-weight: 800;
            letter-spacing: 0.02em;
        }
        .slcg-front-title .sub {
            font-size: 7pt;
            font-weight: 800;
        }
        .slcg-front-topright {
            text-align: right;
            font-size: 6.4pt;
            line-height: 1.2;
            min-width: 17mm;
        }
        .slcg-front-topright .base-code {
            font-weight: 800;
            font-size: 7.2pt;
            color: #111827;
            display: block;
            margin-bottom: 0.8mm;
        }
        .slcg-front-fields {
            font-size: 6.6pt;
            line-height: 1.32;
        }
        .slcg-field-row {
            display: flex;
            align-items: baseline;
            margin-bottom: 0.65mm;
        }
        .slcg-field-lbl {
            width: 34mm;
            color: #1f2937;
            flex-shrink: 0;
        }
        .slcg-field-val {
            font-weight: 800;
            color: #111827;
            text-transform: uppercase;
            white-space: nowrap;
            overflow: hidden;
            text-overflow: ellipsis;
        }
        .slcg-front-bottom {
            position: absolute;
            left: 3mm;
            right: 3mm;
            bottom: 2mm;
            display: flex;
            align-items: flex-end;
            gap: 1.6mm;
        }
        .slcg-front-photo {
            width: 17.5mm;
            height: 21mm;
            border: 0.3mm solid #9aa5b1;
            background: #e5edf5;
            overflow: hidden;
            flex-shrink: 0;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 5.5pt;
            color: #6b7280;
            font-weight: 700;
        }
        .slcg-front-photo img {
            width: 100%;
            height: 100%;
            object-fit: cover;
        }
        .slcg-front-dates {
            flex: 1;
            font-size: 6pt;
            line-height: 1.25;
            min-width: 0;
        }
        .slcg-date-block {
            margin-bottom: 1.1mm;
            white-space: nowrap;
        }
        .slcg-date-val {
            font-weight: 800;
            font-size: 6.6pt;
            display: block;
        }
        .slcg-front-sigs {
            width: 21.5mm;
            text-align: center;
            font-size: 5.5pt;
            line-height: 1.15;
            color: #1f2937;
            flex-shrink: 0;
        }
        .slcg-sig-space {
            height: 6.2mm;
            border-bottom: 0.25mm dotted #9ca3af;
            margin-bottom: 0.4mm;
        }

        /* Back Card */
        .slcg-back-top {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            gap: 2mm;
            margin-bottom: 1.2mm;
        }
        .slcg-back-meta {
            flex: 1;
            font-size: 6.3pt;
            line-height: 1.3;
        }
        .slcg-back-qr {
            width: 13mm;
            height: 13mm;
            border: 0.35mm dotted #111827;
            padding: 0.7mm;
            background: #ffffff;
            flex-shrink: 0;
            display: flex;
            align-items: center;
            justify-content: center;
        }
        .slcg-back-cond-title {
            text-align: center;
            font-size: 6.1pt;
            font-weight: 800;
            margin: 0.8mm 0 1mm;
        }
        .slcg-back-cond {
            font-size: 5.3pt;
            line-height: 1.24;
            color: #111827;
        }
        .slcg-back-cond p {
            margin: 0 0 0.75mm;
        }
        .slcg-back-expiry {
            position: absolute;
            right: 4mm;
            bottom: 2.2mm;
            font-size: 6.5pt;
            font-weight: 700;
        }
        .slcg-valid-till-stamp {
            position: absolute;
            left: 50%;
            top: 56%;
            transform: translate(-50%, -50%);
            border: 0.45mm solid rgba(220, 38, 38, 0.55);
            outline: 0.25mm solid rgba(220, 38, 38, 0.4);
            outline-offset: 0.6mm;
            color: rgba(220, 38, 38, 0.55);
            font-size: 8.5pt;
            font-weight: 800;
            line-height: 1.05;
            letter-spacing: 0.08em;
            text-align: center;
            padding: 1.2mm 3mm;
            pointer-events: none;
            z-index: 1;
        }

        /* A4 Manual Duplex Print Sheet (210mm x 297mm, horizontally centered for exact Front/Back coincidence) */
        #a4PrintSheet {
            display: none;
        }
        @page {
            size: A4 portrait;
            margin: 0;
        }
        @media print {
            body * {
                visibility: hidden !important;
            }
            #a4PrintSheet, #a4PrintSheet * {
                visibility: visible !important;
            }
            #a4PrintSheet {
                display: block !important;
                position: fixed;
                left: 0;
                top: 0;
                width: 210mm;
                height: 297mm;
                margin: 0;
                padding: 0;
                background: #ffffff;
            }
            .a4-card-slot {
                position: absolute;
                top: calc(118.5mm + var(--offset-y, 0mm));
                left: calc(62.5mm + var(--offset-x, 0mm));
                width: 85mm;
                height: 60mm;
                box-sizing: border-box;
            }
            .slcg-card-exact {
                box-shadow: none !important;
                -webkit-print-color-adjust: exact;
                print-color-adjust: exact;
            }
            body.printing-front #a4BackSlot {
                display: none !important;
            }
            body.printing-back #a4FrontSlot {
                display: none !important;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4 pb-5">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4 border-bottom pb-3 no-print">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1 font-weight-bold">
                    <i class="fas fa-id-badge mr-2 text-info"></i>Print SLCG ID
                </h3>
                <small class="text-muted">Real-time search, view details, preview 8.5 cm &times; 6 cm Front &amp; Back ID card, and print aligned on A4</small>
            </div>
            <div class="d-flex flex-wrap align-items-center" style="gap: 0.5rem;">
                <a href="SLCG_User_Registration_Quick_Access.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard">
                    <i class="fas fa-arrow-left mr-1"></i> Back to User Registration
                </a>
                <a href="Home.aspx" class="btn btn-sm btn-outline-primary font-weight-bold">
                    <i class="fas fa-home mr-1"></i> Home
                </a>
                <span class="badge px-3 py-2" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9; font-size: 0.85rem;">
                    <i class="fas fa-database text-primary mr-1"></i> <asp:Label ID="lblHrmsStatus" runat="server" Text="SLCG_HRMS Connected"></asp:Label>
                </span>
            </div>
        </div>

        <asp:Panel ID="pnlStatus" runat="server" Visible="false" CssClass="alert mb-4 shadow-sm" role="alert">
            <asp:Literal ID="litStatus" runat="server"></asp:Literal>
        </asp:Panel>

        <!-- Mode Tabs -->
        <div class="d-flex flex-wrap mb-3 no-print" style="gap: 0.5rem;">
            <button type="button" id="tabBtnSearch" class="btn btn-primary font-weight-bold px-4">
                <i class="fas fa-search mr-1"></i> Search &amp; Print ID
            </button>
            <button type="button" id="tabBtnHistory" class="btn btn-outline-primary font-weight-bold px-4">
                <i class="fas fa-history mr-1"></i> ID Issue History
            </button>
        </div>

        <!-- Step 1: Real-time Search Personnel -->
        <div id="paneSearch" class="print-panel no-print">
            <div class="print-panel-header d-flex justify-content-between align-items-center flex-wrap">
                <div>
                    <h5 class="mb-0 font-weight-bold"><i class="fas fa-search mr-2"></i>Search Personnel (Real-Time)</h5>
                    <small style="color: rgba(255,255,255,0.82);">Type NIC, SLN number, or name to filter matching records instantly.</small>
                </div>
                <span class="badge badge-light text-primary px-3 py-2 font-weight-bold mt-2 mt-sm-0" id="lblLiveCount">0 records</span>
            </div>
            <div class="p-4">
                <div class="row align-items-end mb-3">
                    <div class="col-md-12">
                        <label for="<%= txtSearch.ClientID %>" class="font-weight-bold small text-dark">NIC / Official No (SLN) / Name</label>
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Enter NIC, SLN number, initials, first name, or surname..."></asp:TextBox>
                    </div>
                </div>

                <div class="table-responsive">
                    <table class="table table-hover table-clean mb-0" id="tblIdSearch">
                        <thead>
                            <tr>
                                <th>NIC</th>
                                <th>SLN NO</th>
                                <th>RANK / RATE</th>
                                <th>NAME</th>
                                <th>BASE / SHIP</th>
                                <th class="text-right">ACTION</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr><td colspan="6" class="text-center text-muted py-4">Loading personnel...</td></tr>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>

        <!-- Tab 2: ID Issue History -->
        <div id="paneHistory" class="print-panel no-print" style="display: none;">
            <div class="print-panel-header d-flex justify-content-between align-items-center flex-wrap">
                <div>
                    <h5 class="mb-0 font-weight-bold"><i class="fas fa-history mr-2"></i>ID Card Issue History</h5>
                    <small style="color: rgba(255,255,255,0.82);">View all issued Sri Lanka Coast Guard Identity Cards and preview Front &amp; Back.</small>
                </div>
                <span class="badge badge-light text-primary px-3 py-2 font-weight-bold mt-2 mt-sm-0" id="lblHistoryCount">0 records</span>
            </div>
            <div class="p-4">
                <div class="row mb-3">
                    <div class="col-md-12">
                        <label for="txtHistorySearch" class="font-weight-bold small text-dark">Filter Issue History (NIC, Card No, SLN, Name, or Base/Ship)</label>
                        <input type="text" id="txtHistorySearch" class="form-control" placeholder="Type NIC, Card No, SLN, name, or base..." />
                    </div>
                </div>
                <div class="table-responsive">
                    <table class="table table-hover table-clean mb-0" id="tblIssueHistory">
                        <thead>
                            <tr>
                                <th>DATE OF ISSUE</th>
                                <th>VALID TILL</th>
                                <th>CARD NO</th>
                                <th>REASON</th>
                                <th>NIC</th>
                                <th>SLN NO</th>
                                <th>RANK / RATE</th>
                                <th>NAME</th>
                                <th>BASE / SHIP</th>
                                <th class="text-right">VIEW ISSUED ID</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr><td colspan="10" class="text-center text-muted py-4">Loading issue history...</td></tr>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>

        <!-- Step 2: View Person Details Modal -->
        <div id="modalPersonDetail" class="modal-backdrop-custom">
            <div class="modal-box-lg">
                <div class="print-panel-header d-flex justify-content-between align-items-center">
                    <span class="font-weight-bold"><i class="fas fa-user-check mr-2"></i>Personnel Details &amp; ID Card Settings</span>
                    <button type="button" id="btnClosePersonModal" class="btn btn-sm btn-light font-weight-bold">Close</button>
                </div>
                <div class="p-4">
                    <div class="row">
                        <div class="col-md-12 mb-3 text-center">
                            <div class="d-inline-flex align-items-center justify-content-center rounded border bg-light shadow-sm overflow-hidden" style="width: 115px; height: 135px;">
                                <img id="detPhoto" src="" alt="Photo" style="display: none; width: 100%; height: 100%; object-fit: cover;" />
                                <span id="detNoPhoto" class="text-muted small font-weight-bold">No Photo</span>
                            </div>
                            <div class="mt-2 d-flex justify-content-center align-items-center flex-wrap" style="gap: 0.45rem;">
                                <input type="file" id="fuIdPhoto" accept=".jpg,.jpeg,.png" class="form-control-file form-control-sm" style="width: auto; max-width: 220px;" />
                                <button type="button" id="btnUploadIdPhoto" class="btn btn-sm btn-outline-primary font-weight-bold">
                                    <i class="fas fa-camera mr-1"></i> Upload &amp; Use New Photo
                                </button>
                            </div>
                            <small id="lblPhotoUploadStatus" class="d-block mt-1 text-muted">Upload JPG/PNG (max 2 MB) to update ID card photo before printing.</small>
                        </div>
                        <div class="col-md-4"><div class="detail-label">Category</div><div class="detail-value" id="detCategory">-</div></div>
                        <div class="col-md-4"><div class="detail-label">Rank / Rate</div><div class="detail-value" id="detRankRate">-</div></div>
                        <div class="col-md-4"><div class="detail-label">Official No (SLN)</div><div class="detail-value" id="detSLN">-</div></div>

                        <div class="col-md-4"><div class="detail-label">Surname</div><div class="detail-value" id="detSurname">-</div></div>
                        <div class="col-md-4"><div class="detail-label">Other Names / Initials</div><div class="detail-value" id="detInitials">-</div></div>
                        <div class="col-md-4"><div class="detail-label">Base / Ship</div><div class="detail-value" id="detBase">-</div></div>

                        <div class="col-md-12"><div class="detail-label">Full Name (Name Denoted by Initials)</div><div class="detail-value" id="detFullName">-</div></div>

                        <div class="col-md-3"><div class="detail-label">NIC</div><div class="detail-value" id="detNIC">-</div></div>
                        <div class="col-md-3"><div class="detail-label">Date of Birth</div><div class="detail-value" id="detDOB">-</div></div>
                        <div class="col-md-3"><div class="detail-label">Blood Group</div><div class="detail-value" id="detBlood">-</div></div>
                        <div class="col-md-3"><div class="detail-label">Height</div><div class="detail-value" id="detHeight">-</div></div>

                        <div class="col-md-12"><div class="detail-label">Identification Marks</div><div class="detail-value" id="detMark">-</div></div>
                    </div>

                    <!-- Issued ID Front & Back Preview inside Person Details -->
                    <div class="border rounded bg-white p-3 mb-3">
                        <div class="d-flex justify-content-between align-items-center flex-wrap mb-2">
                            <span class="detail-label mb-0 text-primary">
                                <i class="fas fa-id-card mr-1"></i> <span id="lblDetIssuedHeading">Issued ID Card (Front &amp; Back)</span>
                            </span>
                            <span class="badge badge-info" id="badgePersonIssueCount">0 previous issues</span>
                        </div>
                        <div class="id-card-stage" style="gap: 1rem;">
                            <div>
                                <div class="id-card-wrap-label">Front Side</div>
                                <div id="detFrontHost"></div>
                            </div>
                            <div>
                                <div class="id-card-wrap-label">Back Side</div>
                                <div id="detBackHost"></div>
                            </div>
                        </div>
                        <div id="divPersonHistoryWrap" class="table-responsive mt-2" style="display: none;">
                            <table class="table table-sm table-clean mb-0" id="tblPersonHistory">
                                <thead>
                                    <tr>
                                        <th>ISSUE DATE</th>
                                        <th>VALID TILL</th>
                                        <th>CARD NO</th>
                                        <th>REASON</th>
                                        <th>BASE / SHIP</th>
                                        <th>ISSUED BY</th>
                                    </tr>
                                </thead>
                                <tbody></tbody>
                            </table>
                        </div>
                    </div>

                    <div class="border rounded bg-light p-3 mt-1">
                        <div class="row">
                            <div class="col-md-2 mb-2 mb-md-0">
                                <label for="<%= txtCardNo.ClientID %>" class="detail-label">Card No</label>
                                <asp:TextBox ID="txtCardNo" runat="server" CssClass="form-control form-control-sm" placeholder="e.g. 9417"></asp:TextBox>
                            </div>
                            <div class="col-md-3 mb-2 mb-md-0">
                                <label for="<%= ddlReasonToIssue.ClientID %>" class="detail-label">Reason to Issue</label>
                                <asp:DropDownList ID="ddlReasonToIssue" runat="server" CssClass="form-control form-control-sm">
                                    <asp:ListItem Text="Newly Join" Value="Newly Join"></asp:ListItem>
                                    <asp:ListItem Text="Lost" Value="Lost"></asp:ListItem>
                                    <asp:ListItem Text="Damage" Value="Damage"></asp:ListItem>
                                    <asp:ListItem Text="Expired / Renewal" Value="Expired / Renewal"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-3 mb-2 mb-md-0">
                                <label for="<%= txtDesignation.ClientID %>" class="detail-label">Designation (Optional)</label>
                                <asp:TextBox ID="txtDesignation" runat="server" CssClass="form-control form-control-sm" placeholder="Designation"></asp:TextBox>
                            </div>
                            <div class="col-md-2 mb-2 mb-md-0">
                                <label for="<%= txtDateOfIssue.ClientID %>" class="detail-label">Date of Issue</label>
                                <asp:TextBox ID="txtDateOfIssue" runat="server" TextMode="Date" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <div class="col-md-2">
                                <label for="<%= txtValidTill.ClientID %>" class="detail-label">Valid Till / Expiry</label>
                                <asp:TextBox ID="txtValidTill" runat="server" TextMode="Date" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <hr class="my-3" />
                    <div class="d-flex justify-content-end" style="gap: 0.75rem;">
                        <button type="button" id="btnCancelPersonModal" class="btn btn-outline-secondary font-weight-bold">Close</button>
                        <button type="button" id="btnOpenPrintPreview" class="btn btn-primary font-weight-bold px-4">
                            <i class="fas fa-print mr-1"></i> Print ID Card
                        </button>
                    </div>
                </div>
            </div>
        </div>

        <!-- Step 3: Exact 8.5 cm x 6.0 cm ID Card Print Preview & A4 Duplex Print Modal -->
        <div id="modalPrintPreview" class="modal-backdrop-custom">
            <div class="modal-box-lg" style="max-width: 900px;">
                <div class="print-panel-header d-flex justify-content-between align-items-center">
                    <span class="font-weight-bold"><i class="fas fa-id-card mr-2"></i>ID Card Print Preview (8.5 cm &times; 6.0 cm &mdash; A4 Coincident Duplex)</span>
                    <button type="button" id="btnClosePreviewModal" class="btn btn-sm btn-light font-weight-bold">Close</button>
                </div>
                <div class="p-4">
                    <div class="alert alert-info py-2 px-3 small mb-2">
                        <strong><i class="fas fa-info-circle mr-1"></i> A4 Duplex Printing Procedure:</strong>
                        1) Click <strong>Confirm &amp; Print Front Side</strong> to print Front centered on an A4 sheet.
                        2) Flip the same A4 sheet horizontally (keeping top edge at the top) and re-insert into the printer.
                        3) Click <strong>Confirm &amp; Print Back Side</strong> &mdash; both sides are horizontally centered on A4 (`62.5mm` from each edge) so they coincide directly.
                    </div>

                    <div id="divPreviewPrevIssues" class="alert alert-warning py-2 px-3 small mb-3" style="display: none;"></div>

                    <div class="id-card-stage" id="previewStage">
                        <div>
                            <div class="id-card-wrap-label">Front Side (8.5 cm &times; 6.0 cm)</div>
                            <div id="previewFrontHost"></div>
                        </div>
                        <div>
                            <div class="id-card-wrap-label">Back Side (8.5 cm &times; 6.0 cm)</div>
                            <div id="previewBackHost"></div>
                        </div>
                    </div>

                    <div class="row align-items-center border rounded bg-light p-2 mt-2">
                        <div class="col-md-3 d-flex align-items-center mb-2" style="gap: 0.4rem;">
                            <label for="txtPreviewCardNo" class="small font-weight-bold text-dark mb-0 text-nowrap">Card No:</label>
                            <input type="text" id="txtPreviewCardNo" class="form-control form-control-sm" placeholder="Enter Card No (e.g. 9417)" />
                        </div>
                        <div class="col-md-3 d-flex align-items-center mb-2" style="gap: 0.4rem;">
                            <label for="txtPreviewDateOfIssue" class="small font-weight-bold text-dark mb-0 text-nowrap">Issue Date:</label>
                            <input type="date" id="txtPreviewDateOfIssue" class="form-control form-control-sm" />
                        </div>
                        <div class="col-md-3 d-flex align-items-center mb-2" style="gap: 0.4rem;">
                            <label for="txtPreviewValidTill" class="small font-weight-bold text-dark mb-0 text-nowrap">Expire Date:</label>
                            <input type="date" id="txtPreviewValidTill" class="form-control form-control-sm" />
                        </div>
                        <div class="col-md-3 d-flex align-items-center mb-2" style="gap: 0.4rem;">
                            <label class="small font-weight-bold text-dark mb-0 text-nowrap">X/Y (mm):</label>
                            <input type="number" id="numOffsetX" class="form-control form-control-sm" style="min-width: 0;" value="0" step="0.5" title="Left Offset (mm)" />
                            <input type="number" id="numOffsetY" class="form-control form-control-sm" style="min-width: 0;" value="0" step="0.5" title="Top Offset (mm)" />
                        </div>
                    </div>

                    <hr class="my-3" />
                    <div class="d-flex justify-content-between align-items-center flex-wrap" style="gap: 0.75rem;">
                        <button type="button" id="btnCancelPreviewModal" class="btn btn-outline-secondary font-weight-bold">Back to Details</button>
                        <div class="d-flex flex-wrap" style="gap: 0.65rem;">
                            <button type="button" id="btnPrintFront" class="btn btn-primary font-weight-bold px-3">
                                <i class="fas fa-print mr-1"></i> Confirm &amp; Print Front Side
                            </button>
                            <button type="button" id="btnPrintBack" class="btn btn-success font-weight-bold px-3">
                                <i class="fas fa-print mr-1"></i> Confirm &amp; Print Back Side
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Dedicated A4 Print Sheet (hidden on screen, exact 210mm x 297mm on print) -->
    <div id="a4PrintSheet">
        <div id="a4FrontSlot" class="a4-card-slot"></div>
        <div id="a4BackSlot" class="a4-card-slot"></div>
    </div>

    <!-- Card Templates (Cloned into Preview & A4 Print Sheet) -->
    <template id="tplFrontCard">
        <div class="slcg-card-exact">
            <div class="slcg-front-header">
                <img src="imgs/slcg-crest.png" alt="SLCG" class="slcg-crest" />
                <div class="slcg-front-title">
                    <div class="si">&#3521;&#3530;&#8205;&#3515;&#3539; &#3517;&#3458;&#3482;&#3535; &#3520;&#3545;&#3515;&#3525; &#3462;&#3515;&#3482;&#3530;&#3522;&#3482; - &#3524;&#3536;&#3503;&#3540;&#3505;&#3540;&#3512;&#3530;&#3508;&#3501;</div>
                    <div class="en">SRI LANKA COAST GUARD</div>
                    <div class="sub">IDENTITY CARD</div>
                </div>
                <div class="slcg-front-topright">
                    <span class="base-code">CG 204</span>
                    <div>&#3508;&#3501;&#3530; &#3461;&#3458;&#3482;&#3514;</div>
                    <div>Card No &nbsp; <strong data-bind="cardNo">-</strong></div>
                </div>
            </div>

            <div class="slcg-front-fields">
                <div class="slcg-field-row">
                    <span class="slcg-field-lbl">&#3508;&#3545;&#3525;&#3508;&#3501;&#3530; &#3505;&#3535;&#3512;&#3514; / Surname</span>
                    <span class="slcg-field-val" data-bind="surname">-</span>
                </div>
                <div class="slcg-field-row">
                    <span class="slcg-field-lbl">&#3520;&#3545;&#3505;&#3501;&#3530; &#3505;&#3512;&#3530; / Other Names</span>
                    <span class="slcg-field-val" data-bind="otherNames">-</span>
                </div>
                <div class="slcg-field-row">
                    <span class="slcg-field-lbl">&#3505;&#3538;&#3517;&#3514; / Rank-Rate</span>
                    <span class="slcg-field-val" data-bind="rankRate">-</span>
                </div>
                <div class="slcg-field-row">
                    <span class="slcg-field-lbl">&#3505;&#3538;&#3517; &#3461;&#3458;&#3482;&#3514; / Official No</span>
                    <span class="slcg-field-val" data-bind="sln">-</span>
                </div>
                <div class="slcg-field-row">
                    <span class="slcg-field-lbl">&#3501;&#3505;&#3501;&#3540;&#3515; / Designation</span>
                    <span class="slcg-field-val" data-bind="designation"></span>
                </div>
            </div>

            <div class="slcg-front-bottom">
                <div class="slcg-front-photo">
                    <img data-bind="photoImg" src="" alt="Photo" style="display: none;" />
                    <span data-bind="noPhoto" style="text-align: center; color: #64748b; line-height: 1.15;">
                        <i class="fas fa-user" style="font-size: 1.4rem; color: #94a3b8; display: block; margin-bottom: 1mm;"></i>
                        <span style="font-size: 5.5pt; font-weight: 700;">UPLOAD PHOTO</span>
                    </span>
                </div>
                <div class="slcg-front-dates">
                    <div class="slcg-date-block">
                        <span>&#3490;&#3535;.&#3524;&#3536;.&#3508; &#3461;&#3458;&#3482;&#3514;/ NIC No &nbsp;</span>
                        <strong data-bind="nic">-</strong>
                    </div>
                    <div class="slcg-date-block">
                        <span class="slcg-date-val" data-bind="validTill">-</span>
                        <span>&#3520;&#3517;&#3458;&#3484;&#3540; &#3505;&#3538;&#3512;&#3538; &#3503;&#3538;&#3505;&#3514;/ Valid till</span>
                    </div>
                    <div class="slcg-date-block mb-0">
                        <span class="slcg-date-val" data-bind="dateOfIssue">-</span>
                        <span>&#3505;&#3538;&#3482;&#3540;&#3501;&#3530; &#3482;&#3517; &#3503;&#3538;&#3505;&#3514;/ Date of Issue</span>
                    </div>
                </div>
                <div class="slcg-front-sigs">
                    <div class="slcg-sig-space"></div>
                    <div>&#3461;&#3514;&#3538;&#3501;&#3538;&#3482;&#3515;&#3540;&#3484;&#3546; &#3461;&#3501;&#3530;&#3523;&#3505;/</div>
                    <div class="mb-1">Signature of Holder</div>
                    <div class="slcg-sig-space" style="height: 5mm;"></div>
                    <div>&#3505;&#3538;&#3482;&#3540;&#3501;&#3530; &#3482;&#3515;&#3505; &#3505;&#3538;&#3517;&#3504;&#3535;&#3515;&#3538; /</div>
                    <div>Issuing Officer</div>
                </div>
            </div>
        </div>
    </template>

    <template id="tplBackCard">
        <div class="slcg-card-exact">
            <div class="slcg-back-top">
                <div class="slcg-back-meta">
                    <div class="d-flex justify-content-between mb-1">
                        <span>&#3467;&#3523;/Height &nbsp; <strong data-bind="height">-</strong></span>
                        <span>&#3515;&#3540;&#3504;&#3538;&#3515; &#3484;&#3499;&#3514;/Blood Group &nbsp; <strong style="color: #dc2626;" data-bind="blood">-</strong></span>
                    </div>
                    <div class="d-flex gap-2">
                        <div style="width: 28mm; flex-shrink: 0;">&#3524;&#3507;&#3540;&#3505;&#3535; &#3484;&#3536;&#3505;&#3539;&#3512;&#3546; &#3517;&#3482;&#3540;&#3499;&#3540;<br />Identification Marks</div>
                        <div style="font-weight: 800; text-transform: uppercase;" data-bind="mark">-</div>
                    </div>
                </div>
                <div class="slcg-back-qr" data-bind="qrHost">
                    <img data-bind="qrImg" src="" alt="QR" style="width: 100%; height: 100%; object-fit: contain; display: none;" />
                </div>
            </div>

            <div class="slcg-back-cond-title">&#3505;&#3538;&#3482;&#3540;&#3501;&#3530; &#3482;&#3515;&#3505; &#3517;&#3503; &#3482;&#3548;&#3505;&#3530;&#3503;&#3546;&#3523;&#3538; / Conditions of issue</div>
            <div class="slcg-back-cond">
                <p>1 &nbsp; &#3512;&#3545;&#3512; &#3508;&#3501; &#3505;&#3536;&#3501;&#3538;&#3520;&#3539;&#3512; &#3524;&#3549; &#3523;&#3548;&#3514;&#3535; &#3484;&#3536;&#3505;&#3539;&#3512; &#3508;&#3548;&#3517;&#3538;&#3523;&#3538;&#3514;&#3495; &#3524;&#3535; &#3461;&#3504;&#3530;&#8205;&#3514;&#3482;&#3530;&#3522; &#3495;&#3545;&#3505;&#3515;&#3517;&#3530;, &#3521;&#3530;&#8205;&#3515;&#3539; &#3517;&#3458;&#3482;&#3535; &#3520;&#3545;&#3515;&#3525; &#3462;&#3515;&#3482;&#3530;&#3522;&#3482; &#3503;&#3545;&#3508;&#3535;&#3515;&#3530;&#3501;&#3512;&#3546;&#3505;&#3530;&#3501;&#3540;&#3520; &#3520;&#3545;&#3501; &#3520;&#3524;&#3535;&#3512; &#3503;&#3536;&#3505;&#3530;&#3520;&#3538;&#3514; &#3514;&#3540;&#3501;&#3540;&#3514;&#3538;. &#3523;&#3512;&#3530;&#3511;&#3520;&#3540;&#3520;&#3524;&#3548;&#3501;&#3530; &#3461;&#3504;&#3530;&#8205;&#3514;&#3482;&#3530;&#3522; &#3495;&#3545;&#3505;&#3515;&#3517;&#3530;, &#3521;&#3530;&#8205;&#3515;&#3539; &#3517;&#3458;&#3482;&#3535; &#3520;&#3545;&#3515;&#3525; &#3462;&#3515;&#3482;&#3530;&#3522;&#3482; &#3503;&#3545;&#3508;&#3535;&#3515;&#3530;&#3501;&#3512;&#3546;&#3505;&#3530;&#3501;&#3540; &#3512;&#3542;&#3517;&#3523;&#3530;&#3502;&#3535;&#3505;&#3514;, &#3467;&#3497;&#3540;&#3508;&#3538;&#3517;, &#3512;&#3538;&#3515;&#3538;&#3523;&#3530;&#3523;, &#3512;&#3535;&#3501;&#3515; &#3514;&#3505; &#3517;&#3538;&#3508;&#3538;&#3505;&#3514;&#3495; &#3473;&#3520;&#3538;&#3514; &#3514;&#3540;&#3501;&#3540;&#3514;&#3538;. &nbsp;&nbsp; <strong>&#3503;&#3540;&#3515;&#3482;&#3502;&#3505;&#3514;/ Tel : 041-7501200</strong></p>
                <p>If this card is lost or found, it must be reported to Police &amp; Director General, Department of Sri Lanka Coast Guard Headquarters, Udupila, Mirissa, Matara.</p>
                <p>2 &nbsp; &#3510;&#3517;&#3514;&#3517;&#3501;&#3530; &#3501;&#3536;&#3505;&#3536;&#3501;&#3530;&#3501;&#3535; &#3524;&#3536;&#3515; &#3520;&#3530;&#8205;&#3514;&#3535;&#3490; &#3517;&#3545;&#3523; &#3508;&#3545;&#3505;&#3539; &#3523;&#3538;&#3495;&#3539;&#3512; , &#3520;&#3538;&#3505;&#3535;&#3521; &#3482;&#3538;&#3515;&#3539;&#3512; &#3524;&#3549; &#3461;&#3505;&#3530; &#3508;&#3540;&#3503;&#3530;&#3484;&#3517;&#3514;&#3545;&#3482;&#3540;&#3495; &#3512;&#3535;&#3515;&#3540; &#3482;&#3538;&#3515;&#3539;&#3512; &#3503;&#3497;&#3540;&#3520;&#3512;&#3530; &#3517;&#3536;&#3510;&#3538;&#3514; &#3514;&#3540;&#3501;&#3540; &#3520;&#3515;&#3503;&#3482;&#3538;.<br />Impersonation, alteration, destruction or transfer of this card is personal offences.</p>
            </div>

            <div class="slcg-valid-till-stamp">
                VALID<br />TILL
            </div>

            <div class="slcg-back-expiry">
                Date of Expiry : &nbsp;&nbsp; <span data-bind="validTill">-</span>
            </div>
        </div>
    </template>

    <script>
        (function () {
            var txtSearch = document.getElementById('<%= txtSearch.ClientID %>');
            var txtCardNo = document.getElementById('<%= txtCardNo.ClientID %>');
            var ddlReasonToIssue = document.getElementById('<%= ddlReasonToIssue.ClientID %>');
            var txtDesignation = document.getElementById('<%= txtDesignation.ClientID %>');
            var txtDateOfIssue = document.getElementById('<%= txtDateOfIssue.ClientID %>');
            var txtValidTill = document.getElementById('<%= txtValidTill.ClientID %>');
            var txtPreviewCardNo = document.getElementById('txtPreviewCardNo');
            var txtPreviewDateOfIssue = document.getElementById('txtPreviewDateOfIssue');
            var txtPreviewValidTill = document.getElementById('txtPreviewValidTill');
            var numOffsetX = document.getElementById('numOffsetX');
            var numOffsetY = document.getElementById('numOffsetY');

            var tbody = document.querySelector('#tblIdSearch tbody');
            var lblLiveCount = document.getElementById('lblLiveCount');

            var modalPerson = document.getElementById('modalPersonDetail');
            var modalPreview = document.getElementById('modalPrintPreview');
            var selectedDetail = null;
            var selectedPersonHistory = [];
            var timer = null;
            var histTimer = null;
            var controller = null;

            var tabBtnSearch = document.getElementById('tabBtnSearch');
            var tabBtnHistory = document.getElementById('tabBtnHistory');
            var paneSearch = document.getElementById('paneSearch');
            var paneHistory = document.getElementById('paneHistory');
            var txtHistorySearch = document.getElementById('txtHistorySearch');
            var tbodyHistory = document.querySelector('#tblIssueHistory tbody');
            var lblHistoryCount = document.getElementById('lblHistoryCount');

            if (tabBtnSearch && tabBtnHistory) {
                tabBtnSearch.addEventListener('click', function () {
                    paneSearch.style.display = 'block';
                    paneHistory.style.display = 'none';
                    tabBtnSearch.className = 'btn btn-primary font-weight-bold px-4';
                    tabBtnHistory.className = 'btn btn-outline-primary font-weight-bold px-4';
                });
                tabBtnHistory.addEventListener('click', function () {
                    paneSearch.style.display = 'none';
                    paneHistory.style.display = 'block';
                    tabBtnHistory.className = 'btn btn-primary font-weight-bold px-4';
                    tabBtnSearch.className = 'btn btn-outline-primary font-weight-bold px-4';
                    loadIssueHistory();
                });
            }

            function loadIssueHistory() {
                if (!tbodyHistory) return;
                var q = encodeURIComponent(txtHistorySearch ? txtHistorySearch.value.trim() : '');
                fetch('SLCG_Print_ID.aspx?ajax=history&q=' + q)
                    .then(function (r) { return r.json(); })
                    .then(function (data) {
                        if (!data || !data.ok) return;
                        var rows = data.rows || [];
                        if (lblHistoryCount) lblHistoryCount.textContent = rows.length + ' records';
                        tbodyHistory.innerHTML = '';
                        if (rows.length === 0) {
                            tbodyHistory.innerHTML = '<tr><td colspan="10" class="text-center text-muted py-4">No ID cards issued yet.</td></tr>';
                            return;
                        }
                        rows.forEach(function (r) {
                            var tr = document.createElement('tr');
                            tr.innerHTML =
                                '<td>' + esc(formatDMY(r.dateOfIssue)) + '</td>' +
                                '<td>' + esc(formatDMY(r.validTill)) + '</td>' +
                                '<td><strong>' + esc(r.cardNo) + '</strong></td>' +
                                '<td>' + esc(r.reason) + '</td>' +
                                '<td>' + esc(r.nic) + '</td>' +
                                '<td>' + esc(r.sln) + '</td>' +
                                '<td>' + esc(r.rankRate) + '</td>' +
                                '<td>' + esc(r.fullName) + '</td>' +
                                '<td>' + esc(r.baseShip) + '</td>' +
                                '<td class="text-right"><button type="button" class="btn btn-sm btn-outline-primary font-weight-bold js-view-id" data-nic="' + esc(r.nic) + '">View Issued ID</button></td>';
                            tbodyHistory.appendChild(tr);
                        });
                    });
            }

            if (txtHistorySearch) {
                txtHistorySearch.addEventListener('input', function () {
                    clearTimeout(histTimer);
                    histTimer = setTimeout(loadIssueHistory, 180);
                });
            }
            if (tbodyHistory) {
                tbodyHistory.addEventListener('click', function (e) {
                    var btn = e.target.closest('.js-view-id');
                    if (btn) openPersonByNic(btn.getAttribute('data-nic') || '');
                });
            }

            function esc(s) {
                return String(s || '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
            }

            function formatDMY(iso) {
                if (!iso || iso === '-') return '-';
                var parts = iso.split('-');
                if (parts.length === 3) return parts[2] + '/' + parts[1] + '/' + parts[0];
                return iso;
            }

            function renderTable(rows) {
                tbody.innerHTML = '';
                if (!rows || rows.length === 0) {
                    if (lblLiveCount) lblLiveCount.textContent = '0 records';
                    tbody.innerHTML = '<tr><td colspan="6" class="text-center text-muted py-4">No matching personnel found.</td></tr>';
                    return;
                }
                if (lblLiveCount) lblLiveCount.textContent = rows.length + ' records';
                rows.forEach(function (r) {
                    var tr = document.createElement('tr');
                    tr.innerHTML =
                        '<td>' + esc(r.NATIONAL_ID) + '</td>' +
                        '<td>' + esc(r.OFFICIAL_NO_Navy) + '</td>' +
                        '<td>' + esc(r.RANK_RATE) + '</td>' +
                        '<td>' + esc((r.NAME_initial + ' ' + r.NAME_surname).trim()) + '</td>' +
                        '<td>' + esc(r.BASE) + '</td>' +
                        '<td class="text-right"><button type="button" class="btn btn-sm btn-outline-primary font-weight-bold js-view-id" data-nic="' + esc(r.NATIONAL_ID) + '">View Details</button></td>';
                    tbody.appendChild(tr);
                });
            }

            function searchNow() {
                if (controller) controller.abort();
                controller = typeof AbortController !== 'undefined' ? new AbortController() : null;
                var q = encodeURIComponent(txtSearch.value.trim());
                fetch('SLCG_Print_ID.aspx?ajax=search&q=' + q, controller ? { signal: controller.signal } : {})
                    .then(function (r) { return r.json(); })
                    .then(function (data) {
                        if (data && data.ok) renderTable(data.rows);
                    })
                    .catch(function (err) {
                        if (err && err.name === 'AbortError') return;
                    });
            }

            function openPersonByNic(nic) {
                fetch('SLCG_Print_ID.aspx?ajax=detail&nic=' + encodeURIComponent(nic))
                    .then(function (r) { return r.json(); })
                    .then(function (data) {
                        if (!data || !data.ok || !data.detail) return;
                        selectedDetail = data.detail;
                        selectedPersonHistory = data.history || [];
                        var d = data.detail;

                        document.getElementById('detCategory').textContent = d.category || '-';
                        document.getElementById('detRankRate').textContent = d.rankRate || '-';
                        document.getElementById('detSLN').textContent = d.sln || '-';
                        document.getElementById('detSurname').textContent = d.surname || '-';
                        document.getElementById('detInitials').textContent = d.initials || '-';
                        document.getElementById('detBase').textContent = d.baseShip || '-';
                        document.getElementById('detFullName').textContent = d.fullName || '-';
                        document.getElementById('detNIC').textContent = d.nic || '-';
                        document.getElementById('detDOB').textContent = d.dob || '-';
                        document.getElementById('detBlood').textContent = d.blood || '-';
                        document.getElementById('detHeight').textContent = d.height || '-';
                        document.getElementById('detMark').textContent = d.mark || '-';
                        if (txtCardNo) txtCardNo.value = (d.cardNo && d.cardNo !== '-') ? d.cardNo : '';
                        if (txtDesignation && d.lastDesignation) txtDesignation.value = d.lastDesignation;
                        if (txtDateOfIssue && d.lastIssuedDate) txtDateOfIssue.value = d.lastIssuedDate;
                        if (txtValidTill && d.lastValidTill) txtValidTill.value = d.lastValidTill;

                        var detImg = document.getElementById('detPhoto');
                        var detNo = document.getElementById('detNoPhoto');
                        if (d.photoDataUri) {
                            detImg.src = d.photoDataUri;
                            detImg.style.display = 'block';
                            detNo.style.display = 'none';
                        } else {
                            detImg.src = '';
                            detImg.style.display = 'none';
                            detNo.style.display = 'inline';
                        }

                        var badgeCount = document.getElementById('badgePersonIssueCount');
                        var lblHeading = document.getElementById('lblDetIssuedHeading');
                        var histWrap = document.getElementById('divPersonHistoryWrap');
                        var histBody = document.querySelector('#tblPersonHistory tbody');

                        if (selectedPersonHistory.length > 0) {
                            badgeCount.textContent = selectedPersonHistory.length + ' previous issue(s)';
                            badgeCount.className = 'badge badge-success';
                            lblHeading.textContent = 'Latest Issued ID Card (Front & Back)';
                            histWrap.style.display = 'block';
                            histBody.innerHTML = '';
                            selectedPersonHistory.forEach(function (h) {
                                var tr = document.createElement('tr');
                                tr.innerHTML =
                                    '<td>' + esc(formatDMY(h.dateOfIssue)) + '</td>' +
                                    '<td>' + esc(formatDMY(h.validTill)) + '</td>' +
                                    '<td><strong>' + esc(h.cardNo) + '</strong></td>' +
                                    '<td>' + esc(h.reason) + '</td>' +
                                    '<td>' + esc(h.baseShip) + '</td>' +
                                    '<td>' + esc(h.issuedBy) + '</td>';
                                histBody.appendChild(tr);
                            });
                        } else {
                            badgeCount.textContent = 'Not issued yet';
                            badgeCount.className = 'badge badge-secondary';
                            lblHeading.textContent = 'ID Card Preview (Front & Back)';
                            histWrap.style.display = 'none';
                        }

                        renderCardsInto('detFrontHost', 'detBackHost');
                        modalPerson.style.display = 'flex';
                    });
            }

            tbody.addEventListener('click', function (e) {
                var btn = e.target.closest('.js-view-id');
                if (!btn) return;
                openPersonByNic(btn.getAttribute('data-nic') || '');
            });

            function bindCardNode(node, d) {
                var cardNoVal = (txtCardNo && txtCardNo.value.trim()) ? txtCardNo.value.trim() : (d.cardNo || '-');
                var desigVal = (txtDesignation && txtDesignation.value.trim()) ? txtDesignation.value.trim().toUpperCase() : '';
                var issueVal = (txtDateOfIssue && txtDateOfIssue.value) ? formatDMY(txtDateOfIssue.value) : formatDMY(d.issued);
                var validVal = (txtValidTill && txtValidTill.value) ? formatDMY(txtValidTill.value) : '-';

                var map = {
                    baseShip: d.baseShip || '-',
                    cardNo: cardNoVal,
                    surname: d.surname || '-',
                    otherNames: d.initials || '-',
                    rankRate: d.rankRate || '-',
                    sln: d.sln || '-',
                    designation: desigVal,
                    nic: d.nic || '-',
                    validTill: validVal,
                    dateOfIssue: issueVal,
                    height: d.height || '-',
                    blood: d.blood || '-',
                    mark: d.mark || '-'
                };

                Object.keys(map).forEach(function (k) {
                    var el = node.querySelector('[data-bind="' + k + '"]');
                    if (el) el.textContent = map[k];
                });

                var img = node.querySelector('[data-bind="photoImg"]');
                var noPhoto = node.querySelector('[data-bind="noPhoto"]');
                if (img && noPhoto) {
                    var cardPhoto = d.idCardPhotoUri || '';
                    if (cardPhoto) {
                        img.src = cardPhoto;
                        img.style.display = 'block';
                        noPhoto.style.display = 'none';
                    } else {
                        img.src = '';
                        img.style.display = 'none';
                        noPhoto.style.display = 'inline-block';
                    }
                }

                var qrImg = node.querySelector('[data-bind="qrImg"]');
                if (qrImg && d.qrDataUri) {
                    qrImg.src = d.qrDataUri;
                    qrImg.style.display = 'block';
                }
            }

            function renderCardsInto(frontHostId, backHostId) {
                if (!selectedDetail) return;
                var tplFront = document.getElementById('tplFrontCard');
                var tplBack = document.getElementById('tplBackCard');
                var frontHost = document.getElementById(frontHostId);
                var backHost = document.getElementById(backHostId);
                if (frontHost) {
                    frontHost.innerHTML = '';
                    var fFrag = tplFront.content.cloneNode(true);
                    bindCardNode(fFrag, selectedDetail);
                    frontHost.appendChild(fFrag);
                }
                if (backHost) {
                    backHost.innerHTML = '';
                    var bFrag = tplBack.content.cloneNode(true);
                    bindCardNode(bFrag, selectedDetail);
                    backHost.appendChild(bFrag);
                }
            }

            function renderAllCards() {
                if (!selectedDetail) return;
                renderCardsInto('detFrontHost', 'detBackHost');
                renderCardsInto('previewFrontHost', 'previewBackHost');
                renderCardsInto('a4FrontSlot', 'a4BackSlot');
            }

            function logIdIssue() {
                if (!selectedDetail) return;
                var cardNo = (txtPreviewCardNo && txtPreviewCardNo.value.trim()) ? txtPreviewCardNo.value.trim() : ((txtCardNo && txtCardNo.value.trim()) ? txtCardNo.value.trim() : (selectedDetail.cardNo || ''));
                var desig = (txtDesignation && txtDesignation.value.trim()) ? txtDesignation.value.trim() : '';
                var reason = (ddlReasonToIssue && ddlReasonToIssue.value) ? ddlReasonToIssue.value : '';
                var issueDt = (txtPreviewDateOfIssue && txtPreviewDateOfIssue.value) ? txtPreviewDateOfIssue.value : ((txtDateOfIssue && txtDateOfIssue.value) ? txtDateOfIssue.value : '');
                var validDt = (txtPreviewValidTill && txtPreviewValidTill.value) ? txtPreviewValidTill.value : ((txtValidTill && txtValidTill.value) ? txtValidTill.value : '');
                var nameWithInit = ((selectedDetail.initials || '') + ' ' + (selectedDetail.surname || '')).trim() || (selectedDetail.fullName || '');

                var url = 'SLCG_Print_ID.aspx?ajax=logissue' +
                    '&nic=' + encodeURIComponent(selectedDetail.nic || '') +
                    '&sln=' + encodeURIComponent(selectedDetail.sln || '') +
                    '&cardNo=' + encodeURIComponent(cardNo) +
                    '&rankRate=' + encodeURIComponent(selectedDetail.rankRate || '') +
                    '&fullName=' + encodeURIComponent(nameWithInit) +
                    '&baseShip=' + encodeURIComponent(selectedDetail.baseShip || '') +
                    '&designation=' + encodeURIComponent(desig) +
                    '&reason=' + encodeURIComponent(reason) +
                    '&dateOfIssue=' + encodeURIComponent(issueDt) +
                    '&validTill=' + encodeURIComponent(validDt);

                fetch(url).then(function () {
                    if (paneHistory && paneHistory.style.display !== 'none') loadIssueHistory();
                });
            }

            function applyOffsets() {
                var ox = (numOffsetX && numOffsetX.value) ? parseFloat(numOffsetX.value) || 0 : 0;
                var oy = (numOffsetY && numOffsetY.value) ? parseFloat(numOffsetY.value) || 0 : 0;
                var sheet = document.getElementById('a4PrintSheet');
                if (sheet) {
                    sheet.style.setProperty('--offset-x', ox + 'mm');
                    sheet.style.setProperty('--offset-y', oy + 'mm');
                }
            }

            function addThreeYearsIso(isoDate) {
                if (!isoDate) return '';
                var parts = isoDate.split('-');
                if (parts.length !== 3) return '';
                var y = parseInt(parts[0], 10) + 3;
                var m = parseInt(parts[1], 10) - 1;
                var d = parseInt(parts[2], 10);
                var dt = new Date(y, m, d);
                if (isNaN(dt.getTime())) return '';
                var mm = String(dt.getMonth() + 1).padStart(2, '0');
                var dd = String(dt.getDate()).padStart(2, '0');
                return dt.getFullYear() + '-' + mm + '-' + dd;
            }

            function refreshQrForPreview() {
                if (!selectedDetail) return;
                var cardNo = (txtPreviewCardNo && txtPreviewCardNo.value.trim()) ? txtPreviewCardNo.value.trim() : ((txtCardNo && txtCardNo.value.trim()) ? txtCardNo.value.trim() : '');
                var validTill = (txtPreviewValidTill && txtPreviewValidTill.value) ? formatDMY(txtPreviewValidTill.value) : ((txtValidTill && txtValidTill.value) ? formatDMY(txtValidTill.value) : '');
                fetch('SLCG_Print_ID.aspx?ajax=qr&nic=' + encodeURIComponent(selectedDetail.nic || '') +
                    '&cardNo=' + encodeURIComponent(cardNo) +
                    '&validTill=' + encodeURIComponent(validTill))
                    .then(function (r) { return r.json(); })
                    .then(function (data) {
                        if (data && data.ok && data.qrDataUri) {
                            selectedDetail.qrDataUri = data.qrDataUri;
                            renderAllCards();
                        }
                    });
            }

            document.getElementById('btnOpenPrintPreview').addEventListener('click', function () {
                if (!selectedDetail) return;
                if (txtPreviewCardNo && txtCardNo) txtPreviewCardNo.value = txtCardNo.value;
                if (txtPreviewDateOfIssue && txtDateOfIssue) txtPreviewDateOfIssue.value = txtDateOfIssue.value || selectedDetail.issued || '';
                if (txtPreviewValidTill && txtValidTill) txtPreviewValidTill.value = txtValidTill.value || addThreeYearsIso(txtPreviewDateOfIssue ? txtPreviewDateOfIssue.value : '');

                var prevBox = document.getElementById('divPreviewPrevIssues');
                if (prevBox) {
                    if (selectedPersonHistory && selectedPersonHistory.length > 0) {
                        var itemsHtml = selectedPersonHistory.map(function (h) {
                            return '<li><strong>Card No: ' + esc(h.cardNo) + '</strong> &mdash; Issued: ' + esc(formatDMY(h.dateOfIssue)) +
                                ', Valid Till: ' + esc(formatDMY(h.validTill)) +
                                (h.reason && h.reason !== '-' ? ', Reason: ' + esc(h.reason) : '') + '</li>';
                        }).join('');
                        prevBox.innerHTML = '<strong><i class="fas fa-exclamation-triangle mr-1"></i> Previously Issued ID(s) Found (' + selectedPersonHistory.length + '):</strong>' +
                            '<ul class="mb-0 mt-1 pl-3">' + itemsHtml + '</ul>';
                        prevBox.style.display = 'block';
                    } else {
                        prevBox.innerHTML = '';
                        prevBox.style.display = 'none';
                    }
                }
                var cardNo = (txtCardNo && txtCardNo.value.trim()) ? txtCardNo.value.trim() : '';
                var validTill = (txtValidTill && txtValidTill.value) ? formatDMY(txtValidTill.value) : '';
                fetch('SLCG_Print_ID.aspx?ajax=qr&nic=' + encodeURIComponent(selectedDetail.nic || '') +
                    '&cardNo=' + encodeURIComponent(cardNo) +
                    '&validTill=' + encodeURIComponent(validTill))
                    .then(function (r) { return r.json(); })
                    .then(function (data) {
                        if (data && data.ok && data.qrDataUri) {
                            selectedDetail.qrDataUri = data.qrDataUri;
                        }
                        renderAllCards();
                        modalPerson.style.display = 'none';
                        modalPreview.style.display = 'flex';
                    })
                    .catch(function () {
                        renderAllCards();
                        modalPerson.style.display = 'none';
                        modalPreview.style.display = 'flex';
                    });
            });

            if (txtDateOfIssue) {
                txtDateOfIssue.addEventListener('change', function () {
                    var exp = addThreeYearsIso(txtDateOfIssue.value);
                    if (exp && txtValidTill) txtValidTill.value = exp;
                });
            }

            if (txtPreviewDateOfIssue) {
                txtPreviewDateOfIssue.addEventListener('change', function () {
                    if (txtDateOfIssue) txtDateOfIssue.value = txtPreviewDateOfIssue.value;
                    var exp = addThreeYearsIso(txtPreviewDateOfIssue.value);
                    if (exp) {
                        if (txtValidTill) txtValidTill.value = exp;
                        if (txtPreviewValidTill) txtPreviewValidTill.value = exp;
                    }
                    renderAllCards();
                    refreshQrForPreview();
                });
            }

            if (txtPreviewValidTill) {
                txtPreviewValidTill.addEventListener('change', function () {
                    if (txtValidTill) txtValidTill.value = txtPreviewValidTill.value;
                    renderAllCards();
                    refreshQrForPreview();
                });
            }

            if (txtPreviewCardNo) {
                var cardNoTimer = null;
                txtPreviewCardNo.addEventListener('input', function () {
                    if (txtCardNo) txtCardNo.value = txtPreviewCardNo.value;
                    renderAllCards();
                    clearTimeout(cardNoTimer);
                    cardNoTimer = setTimeout(function () {
                        if (!selectedDetail) return;
                        var cardNo = txtPreviewCardNo.value.trim();
                        var validTill = (txtValidTill && txtValidTill.value) ? formatDMY(txtValidTill.value) : '';
                        fetch('SLCG_Print_ID.aspx?ajax=qr&nic=' + encodeURIComponent(selectedDetail.nic || '') +
                            '&cardNo=' + encodeURIComponent(cardNo) +
                            '&validTill=' + encodeURIComponent(validTill))
                            .then(function (r) { return r.json(); })
                            .then(function (data) {
                                if (data && data.ok && data.qrDataUri) {
                                    selectedDetail.qrDataUri = data.qrDataUri;
                                    renderAllCards();
                                }
                            });
                    }, 220);
                });
            }

            function printExactSide(side) {
                applyOffsets();
                logIdIssue();
                var slotEl = document.getElementById(side === 'front' ? 'a4FrontSlot' : 'a4BackSlot');
                var styleEl = document.getElementById('slcgPrintStyles');
                if (!slotEl || !styleEl) {
                    document.body.classList.remove('printing-front', 'printing-back');
                    document.body.classList.add(side === 'front' ? 'printing-front' : 'printing-back');
                    window.print();
                    return;
                }

                var offX = (numOffsetX && numOffsetX.value) ? (parseFloat(numOffsetX.value) || 0) : 0;
                var offY = (numOffsetY && numOffsetY.value) ? (parseFloat(numOffsetY.value) || 0) : 0;
                var topMm = 118.5 + offY;
                var leftMm = 62.5 + offX;

                var oldFrame = document.getElementById('slcgPrintFrame');
                if (oldFrame) oldFrame.parentNode.removeChild(oldFrame);

                var iframe = document.createElement('iframe');
                iframe.id = 'slcgPrintFrame';
                iframe.style.position = 'fixed';
                iframe.style.right = '0';
                iframe.style.bottom = '0';
                iframe.style.width = '0';
                iframe.style.height = '0';
                iframe.style.border = '0';
                document.body.appendChild(iframe);

                var doc = iframe.contentWindow.document;
                doc.open();
                doc.write('<!DOCTYPE html><html><head><base href="' + window.location.href + '">' +
                    '<style>' + styleEl.innerHTML +
                    '@page{size:A4 portrait;margin:0;}' +
                    'html,body{width:210mm;height:297mm;margin:0!important;padding:0!important;overflow:hidden!important;background:#fff!important;-webkit-print-color-adjust:exact;print-color-adjust:exact;}' +
                    '#a4PrintSheet{display:block!important;position:relative!important;width:210mm!important;height:297mm!important;margin:0!important;padding:0!important;background:#fff!important;}' +
                    '.print-slot{position:absolute;top:' + topMm + 'mm;left:' + leftMm + 'mm;width:85mm;height:60mm;box-sizing:border-box;}' +
                    '.slcg-card-exact{width:85mm!important;height:60mm!important;box-shadow:none!important;-webkit-print-color-adjust:exact;print-color-adjust:exact;}' +
                    '@media print{html,body,#a4PrintSheet,#a4PrintSheet *{visibility:visible!important;}}' +
                    '</style></head><body>' +
                    '<div id="a4PrintSheet"><div class="print-slot">' + slotEl.innerHTML + '</div></div>' +
                    '</body></html>');
                doc.close();

                var printed = false;
                function triggerIframePrint() {
                    if (printed) return;
                    printed = true;
                    try {
                        iframe.contentWindow.focus();
                        iframe.contentWindow.print();
                    } catch (e) { }
                }

                var imgs = doc.querySelectorAll('img');
                var pending = 0;
                for (var i = 0; i < imgs.length; i++) {
                    if (!imgs[i].complete) {
                        pending++;
                        imgs[i].addEventListener('load', function () {
                            pending--;
                            if (pending <= 0) setTimeout(triggerIframePrint, 80);
                        });
                        imgs[i].addEventListener('error', function () {
                            pending--;
                            if (pending <= 0) setTimeout(triggerIframePrint, 80);
                        });
                    }
                }
                if (pending === 0) {
                    setTimeout(triggerIframePrint, 120);
                } else {
                    setTimeout(triggerIframePrint, 1200);
                }
            }

            document.getElementById('btnPrintFront').addEventListener('click', function () {
                printExactSide('front');
            });

            document.getElementById('btnPrintBack').addEventListener('click', function () {
                printExactSide('back');
            });

            window.addEventListener('afterprint', function () {
                document.body.classList.remove('printing-front', 'printing-back');
            });

            document.getElementById('btnClosePersonModal').addEventListener('click', function () { modalPerson.style.display = 'none'; });
            document.getElementById('btnCancelPersonModal').addEventListener('click', function () { modalPerson.style.display = 'none'; });
            document.getElementById('btnClosePreviewModal').addEventListener('click', function () { modalPreview.style.display = 'none'; });
            document.getElementById('btnCancelPreviewModal').addEventListener('click', function () {
                modalPreview.style.display = 'none';
                modalPerson.style.display = 'flex';
            });

            var fuIdPhoto = document.getElementById('fuIdPhoto');
            var btnUploadIdPhoto = document.getElementById('btnUploadIdPhoto');
            var lblPhotoUploadStatus = document.getElementById('lblPhotoUploadStatus');

            if (btnUploadIdPhoto && fuIdPhoto) {
                btnUploadIdPhoto.addEventListener('click', function () {
                    if (!selectedDetail || !selectedDetail.nic) return;
                    if (!fuIdPhoto.files || fuIdPhoto.files.length === 0) {
                        if (lblPhotoUploadStatus) {
                            lblPhotoUploadStatus.className = 'd-block mt-1 text-danger font-weight-bold';
                            lblPhotoUploadStatus.textContent = 'Please select a JPG or PNG photo first.';
                        }
                        return;
                    }
                    var file = fuIdPhoto.files[0];
                    if (file.size > 2 * 1024 * 1024) {
                        if (lblPhotoUploadStatus) {
                            lblPhotoUploadStatus.className = 'd-block mt-1 text-danger font-weight-bold';
                            lblPhotoUploadStatus.textContent = 'Photo must be 2 MB or smaller.';
                        }
                        return;
                    }
                    var fd = new FormData();
                    fd.append('nic', selectedDetail.nic);
                    fd.append('photo', file);
                    btnUploadIdPhoto.disabled = true;
                    if (lblPhotoUploadStatus) {
                        lblPhotoUploadStatus.className = 'd-block mt-1 text-info font-weight-bold';
                        lblPhotoUploadStatus.textContent = 'Uploading photo...';
                    }
                    fetch('SLCG_Print_ID.aspx?ajax=uploadphoto', { method: 'POST', body: fd })
                        .then(function (r) { return r.json(); })
                        .then(function (data) {
                            btnUploadIdPhoto.disabled = false;
                            if (data && data.ok && data.photoDataUri) {
                                selectedDetail.photoDataUri = data.photoDataUri;
                                selectedDetail.idCardPhotoUri = data.photoDataUri;
                                var detPhoto = document.getElementById('detPhoto');
                                var detNoPhoto = document.getElementById('detNoPhoto');
                                if (detPhoto && detNoPhoto) {
                                    detPhoto.src = data.photoDataUri;
                                    detPhoto.style.display = 'block';
                                    detNoPhoto.style.display = 'none';
                                }
                                renderAllCards();
                                fuIdPhoto.value = '';
                                if (lblPhotoUploadStatus) {
                                    lblPhotoUploadStatus.className = 'd-block mt-1 text-success font-weight-bold';
                                    lblPhotoUploadStatus.textContent = 'New photo uploaded and applied to ID card preview.';
                                }
                            } else {
                                if (lblPhotoUploadStatus) {
                                    lblPhotoUploadStatus.className = 'd-block mt-1 text-danger font-weight-bold';
                                    lblPhotoUploadStatus.textContent = (data && data.error) ? data.error : 'Unable to upload photo.';
                                }
                            }
                        })
                        .catch(function () {
                            btnUploadIdPhoto.disabled = false;
                            if (lblPhotoUploadStatus) {
                                lblPhotoUploadStatus.className = 'd-block mt-1 text-danger font-weight-bold';
                                lblPhotoUploadStatus.textContent = 'Upload failed. Please try again.';
                            }
                        });
                });
            }

            txtSearch.addEventListener('input', function () {
                clearTimeout(timer);
                timer = setTimeout(searchNow, 180);
            });

            searchNow();
        })();
    </script>
</asp:Content>
