<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Error.aspx.cs" Inherits="CG_Dashboard.Error" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Application Error - SLCG Internal Portal</title>
    <link href="bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body {
            background: #f4f7fa;
            font-family: "Segoe UI", Tahoma, Geneva, Verdana, sans-serif;
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            margin: 0;
            padding: 20px;
        }
        .err-card {
            max-width: 580px;
            width: 100%;
            background: #ffffff;
            border: 1px solid #d5e2ec;
            border-top: 5px solid #0d3b66;
            border-radius: 10px;
            box-shadow: 0 8px 24px rgba(13, 59, 102, 0.08);
            padding: 2rem;
        }
        .err-title {
            color: #0d3b66;
            font-weight: 700;
            font-size: 1.4rem;
            margin-bottom: 0.75rem;
        }
        .err-meta {
            background: #f8fbfe;
            border: 1px solid #e1ebf4;
            border-radius: 6px;
            padding: 0.75rem 1rem;
            font-size: 0.88rem;
            color: #3a4f66;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="err-card">
            <div class="err-title">An unexpected error occurred</div>
            <p class="text-muted mb-3">
                The application encountered an issue while processing your request. The error details have been recorded in the server log for IT review.
            </p>
            <div class="err-meta mb-4">
                <div><strong>Time (UTC):</strong> <asp:Label ID="lblTime" runat="server" /></div>
                <div id="divRef" runat="server" visible="false"><strong>Reference:</strong> <asp:Label ID="lblRef" runat="server" /></div>
                <div id="divPage" runat="server" visible="false"><strong>Requested Page:</strong> <asp:Label ID="lblPage" runat="server" /></div>
                <div id="divSummary" runat="server" visible="false" class="mt-2 pt-2 border-top text-danger"><strong>Error Detail:</strong> <asp:Label ID="lblSummary" runat="server" /></div>
            </div>
            <div class="d-flex flex-wrap gap-2">
                <a href="Home.aspx" class="btn btn-primary mr-2">Return to Home</a>
                <a href="UserLogin.aspx" class="btn btn-outline-secondary">Sign In</a>
            </div>
        </div>
    </form>
</body>
</html>
