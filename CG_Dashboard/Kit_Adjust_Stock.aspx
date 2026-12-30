<%@ Page Title="Adjust Quantity - Kit Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Kit_Adjust_Stock.aspx.cs" Inherits="CG_Dashboard.Kit_Adjust_Stock" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .kit-card {
            border-radius: 12px;
            border: 1px solid #d5e2ec;
            overflow: hidden;
            background: #ffffff;
        }
        body.slcg-app:not(.home-dashboard) .kit-card > .card-header {
            background: #f3f7fb !important;
            color: #0d3b66 !important;
            border-bottom: 1px solid #d5e2ec !important;
        }
        .kit-tabs .nav-link {
            font-weight: 600;
            color: #3a4f66;
            background: #eef3f8;
            border: 1px solid #d5e2ec;
            border-radius: 8px 8px 0 0;
            padding: 0.65rem 1.25rem;
            margin-right: 6px;
        }
        .kit-tabs .nav-link.active {
            background-color: #0d3b66 !important;
            color: #ffffff !important;
            border-color: #0d3b66 !important;
        }
        .kit-form .form-control {
            width: 100% !important;
            min-height: 38px;
            border-radius: 8px;
            border: 1px solid #c5d4e2;
            font-size: 0.92rem;
        }
        .kit-table th {
            background-color: #0d3b66 !important;
            color: #ffffff !important;
            font-weight: 600;
            font-size: 0.84rem;
            white-space: nowrap;
        }
        .kit-table td {
            vertical-align: middle !important;
            font-size: 0.87rem;
        }
        .kit-stock-hint {
            background: #edf6fb;
            border: 1px solid #bfdced;
            border-left: 4px solid #135a7c;
            border-radius: 8px;
            padding: 0.65rem 0.9rem;
            font-size: 0.9rem;
            color: #17364b;
        }
        .kit-combo {
            position: relative;
        }
        .kit-combo-input {
            padding-right: 2.2rem !important;
            cursor: text;
            background-color: #ffffff;
        }
        .kit-combo-arrow {
            position: absolute;
            right: 12px;
            top: 50%;
            transform: translateY(-50%);
            color: #4a6278;
            pointer-events: none;
            font-size: 0.85rem;
        }
        .kit-combo-menu {
            position: absolute;
            top: 100%;
            left: 0;
            right: 0;
            z-index: 1055;
            background: #ffffff;
            border: 1px solid #b8cde0;
            border-radius: 8px;
            box-shadow: 0 10px 25px rgba(13, 59, 102, 0.16);
            max-height: 250px;
            overflow-y: auto;
            display: none;
            margin-top: 3px;
        }
        .kit-combo-option {
            padding: 0.5rem 0.85rem;
            font-size: 0.9rem;
            color: #102a43;
            cursor: pointer;
            border-bottom: 1px solid #f0f4f8;
        }
        .kit-combo-option:hover,
        .kit-combo-option.active {
            background-color: #edf5fc;
            color: #0d3b66;
            font-weight: 600;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-3 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-sliders-h mr-2 text-warning"></i>Adjust Stock Quantity
                </h3>
                <small class="text-muted">Administrative stock adjustment (+ / -) with mandatory reason and full audit trail</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="Kit_Management_Quick_Access.aspx" class="btn btn-sm btn-outline-primary font-weight-bold mr-2">
                    <i class="fas fa-arrow-left mr-1"></i> Back to Kit Management
                </a>
                <a href="Home.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2">
                    <i class="fas fa-home mr-1"></i> Home
                </a>
                <span class="badge px-3 py-2 fs-6" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9;">
                    <i class="fas fa-map-marker-alt text-danger mr-1"></i> Station: <asp:Label ID="lblCurrentStation" runat="server" />
                </span>
            </div>
        </div>

        <asp:Panel ID="pnlStatus" runat="server" Visible="false" CssClass="alert shadow-sm mb-3">
            <asp:Label ID="lblStatus" runat="server" />
        </asp:Panel>

        <ul class="nav nav-tabs kit-tabs mb-3">
            <li class="nav-item">
                <asp:LinkButton ID="lnkTabAdjust" runat="server" CssClass="nav-link active" OnClick="lnkTabAdjust_Click" CausesValidation="false">
                    <i class="fas fa-sliders-h mr-1"></i> Adjust Quantity
                </asp:LinkButton>
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="lnkTabHistory" runat="server" CssClass="nav-link" OnClick="lnkTabHistory_Click" CausesValidation="false">
                    <i class="fas fa-history mr-1"></i> Adjustment History
                </asp:LinkButton>
            </li>
        </ul>

        <!-- TAB 1: ADJUST QUANTITY -->
        <asp:Panel ID="pnlTabAdjust" runat="server" Visible="true">
            <asp:HiddenField ID="hdnEntryToken" runat="server" />
            <div class="row">
                <div class="col-lg-6 mb-4">
                    <div class="card kit-card shadow-sm">
                        <div class="card-header py-2 px-3">
                            <span class="font-weight-bold text-primary"><i class="fas fa-edit mr-2"></i>Stock Adjustment Entry</span>
                        </div>
                        <div class="card-body kit-form p-3">
                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <label class="font-weight-bold small">Adjustment No <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtAdjustmentNo" runat="server" CssClass="form-control" MaxLength="60" />
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label class="font-weight-bold small">Adjustment Date <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtAdjustmentDate" runat="server" CssClass="form-control" TextMode="Date" />
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label class="font-weight-bold small">Store / Station <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtStoreLocation" runat="server" CssClass="form-control" MaxLength="150" />
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label class="font-weight-bold small">Kit Category</label>
                                    <asp:DropDownList ID="ddlKitCategory" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlKitCategory_SelectedIndexChanged" />
                                </div>
                            </div>

                            <div class="mb-3">
                                <label class="font-weight-bold small">Kit Item <span class="text-danger">*</span></label>
                                <div class="kit-combo">
                                    <input type="text" id="kitItemComboInput" class="form-control kit-combo-input" autocomplete="off"
                                        placeholder="-- Select or type Kit Item --" />
                                    <i class="fas fa-chevron-down kit-combo-arrow"></i>
                                    <div id="kitItemComboMenu" class="kit-combo-menu"></div>
                                </div>
                                <asp:DropDownList ID="ddlKitItem" runat="server" CssClass="d-none" AutoPostBack="true" OnSelectedIndexChanged="ddlKitItem_SelectedIndexChanged" />
                            </div>

                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <label class="font-weight-bold small">Size <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddlItemSize" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlItemSize_SelectedIndexChanged" />
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label class="font-weight-bold small">Stock Condition <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddlStockCondition" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlStockCondition_SelectedIndexChanged" />
                                </div>
                            </div>

                            <div class="kit-stock-hint mb-3">
                                <i class="fas fa-warehouse mr-1 text-primary"></i>
                                Current Stock On Hand: <strong><asp:Label ID="lblCurrentStock" runat="server" Text="0" /></strong>
                                <span class="text-muted ml-1">(<asp:Label ID="lblItemUom" runat="server" Text="Nos" />)</span>
                            </div>

                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <label class="font-weight-bold small">Adjustment Type (+ / -) <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddlDirection" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="+ Add Stock (+)" Value="+" />
                                        <asp:ListItem Text="- Deduct Stock (-)" Value="-" />
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label class="font-weight-bold small">Quantity to Adjust <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtAdjustQty" runat="server" CssClass="form-control" TextMode="Number" step="1" min="1" Text="1" />
                                </div>
                            </div>

                            <div class="mb-3">
                                <label class="font-weight-bold small">Reason for Adjustment <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtReason" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="400"
                                    placeholder="Enter clear reason (e.g. Physical stock-take variance, Opening balance correction)..." />
                            </div>

                            <asp:Button ID="btnApplyAdjustment" runat="server" Text="Apply Stock Adjustment"
                                CssClass="btn btn-primary btn-block font-weight-bold w-100"
                                OnClick="btnApplyAdjustment_Click" CausesValidation="false"
                                OnClientClick="return confirm('Apply this stock quantity adjustment?');" />
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- TAB 2: ADJUSTMENT HISTORY -->
        <asp:Panel ID="pnlTabHistory" runat="server" Visible="false">
            <div class="card kit-card shadow-sm">
                <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center flex-wrap">
                    <span class="font-weight-bold text-primary"><i class="fas fa-history mr-2"></i>Stock Adjustment History</span>
                    <div class="d-flex align-items-center mt-2 mt-md-0">
                        <asp:TextBox ID="txtHistorySearch" runat="server" CssClass="form-control form-control-sm mr-2"
                            placeholder="Filter by Adj No, Item, Reason..." Style="width:240px;" />
                        <asp:Button ID="btnFilterHistory" runat="server" Text="Filter" CssClass="btn btn-sm btn-primary font-weight-bold"
                            OnClick="btnFilterHistory_Click" CausesValidation="false" />
                    </div>
                </div>
                <div class="card-body p-0 table-responsive">
                    <asp:GridView ID="gvAdjustHistory" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-sm table-bordered table-hover kit-table mb-0"
                        EmptyDataText="No stock adjustments recorded yet."
                        OnRowCommand="gvAdjustHistory_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="AdjustmentNo" HeaderText="Adj No" ItemStyle-Font-Bold="true" />
                            <asp:BoundField DataField="AdjustmentDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="ItemCode" HeaderText="Code" />
                            <asp:BoundField DataField="ItemName" HeaderText="Kit Item" />
                            <asp:BoundField DataField="ItemSize" HeaderText="Size" />
                            <asp:BoundField DataField="StockCondition" HeaderText="Condition" />
                            <asp:TemplateField HeaderText="Adjustment" ItemStyle-CssClass="text-right font-weight-bold">
                                <ItemTemplate>
                                    <span class='<%# Convert.ToString(Eval("AdjustmentDirection")) == "+" ? "text-success" : "text-danger" %>'>
                                        <%# Eval("AdjustmentDirection") %><%# Convert.ToDecimal(Eval("Quantity")).ToString("0.##") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="BalanceBefore" HeaderText="Before" DataFormatString="{0:0.##}" ItemStyle-CssClass="text-right" />
                            <asp:BoundField DataField="BalanceAfter" HeaderText="After" DataFormatString="{0:0.##}" ItemStyle-CssClass="text-right font-weight-bold" />
                            <asp:BoundField DataField="Reason" HeaderText="Reason" />
                            <asp:BoundField DataField="CreatedBy" HeaderText="By" />
                            <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center">
                                <ItemTemplate>
                                    <span class='<%# string.Equals(Convert.ToString(Eval("Status")), "Voided", StringComparison.OrdinalIgnoreCase) ? "badge badge-danger" : "badge badge-success" %>'>
                                        <%# Eval("Status") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Action" ItemStyle-CssClass="text-center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkVoidAdj" runat="server" CommandName="VoidAdjustment"
                                        CommandArgument='<%# Eval("AdjustmentID") %>'
                                        CssClass="btn btn-xs btn-sm btn-outline-danger py-0 px-2" CausesValidation="false"
                                        Visible='<%# CanVoidTransaction && !string.Equals(Convert.ToString(Eval("Status")), "Voided", StringComparison.OrdinalIgnoreCase) %>'
                                        OnClientClick="return confirm('Void this stock adjustment and revert the stock balance?');">
                                        Void
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>
    </div>

    <script>
        (function () {
            var comboInput = document.getElementById('kitItemComboInput');
            var menu = document.getElementById('kitItemComboMenu');
            var ddl = document.getElementById('<%= ddlKitItem.ClientID %>');
            if (!comboInput || !menu || !ddl) return;

            var items = [];
            for (var i = 0; i < ddl.options.length; i++) {
                var val = ddl.options[i].value;
                if (!val || val === '0') continue;
                items.push({ value: val, text: ddl.options[i].text });
            }

            function syncInputFromDdl() {
                comboInput.value = (ddl.value && ddl.value !== '0' && ddl.selectedIndex >= 0) ? ddl.options[ddl.selectedIndex].text : '';
            }

            function chooseItem(item) {
                comboInput.value = item.text;
                menu.style.display = 'none';
                if (ddl.value !== item.value) {
                    ddl.value = item.value;
                    if (typeof ddl.onchange === 'function') ddl.onchange();
                    else __doPostBack('<%= ddlKitItem.UniqueID %>', '');
                }
            }

            function renderMenu(filterText) {
                var term = (filterText || '').trim().toLowerCase();
                menu.innerHTML = '';
                var matches = items.filter(function (it) { return !term || it.text.toLowerCase().indexOf(term) !== -1; });
                if (matches.length === 0) {
                    menu.innerHTML = '<div class="kit-combo-option text-muted">No matching kit items</div>';
                    menu.style.display = 'block';
                    return;
                }
                matches.forEach(function (it) {
                    var div = document.createElement('div');
                    div.className = 'kit-combo-option' + (ddl.value === it.value ? ' active' : '');
                    div.textContent = it.text;
                    div.addEventListener('mousedown', function (e) { e.preventDefault(); chooseItem(it); });
                    menu.appendChild(div);
                });
                menu.style.display = 'block';
            }

            comboInput.addEventListener('focus', function () { comboInput.select(); renderMenu(''); });
            comboInput.addEventListener('input', function () { renderMenu(comboInput.value); });
            comboInput.addEventListener('keydown', function (e) {
                if (e.key === 'Enter') {
                    e.preventDefault();
                    var term = (comboInput.value || '').trim().toLowerCase();
                    var first = items.find(function (it) { return !term || it.text.toLowerCase().indexOf(term) !== -1; });
                    if (first) chooseItem(first);
                } else if (e.key === 'Escape') {
                    menu.style.display = 'none';
                    syncInputFromDdl();
                }
            });
            comboInput.addEventListener('blur', function () {
                setTimeout(function () { menu.style.display = 'none'; syncInputFromDdl(); }, 160);
            });
            syncInputFromDdl();
        })();
    </script>
</asp:Content>
