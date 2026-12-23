<%@ Page Title="" Language="C#" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="true"
    CodeFile="LimitApproval.aspx.cs" Inherits="CashLimitModification_LimitApproval" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Cash Limit
    Approval&nbsp;
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table width="100%">
        <tr>
            <td colspan="7">
                <h5 style="color: #002b80; font-weight: bold; margin-right: 8px">
                    &nbsp;</h5>
            </td>
        </tr>
    </table>
    <script type="text/javascript">

        function CheckAll(GrdCashLimit) {
            var grv = document.getElementById("ctl00_CPH2_GrdCashLimit");
            var checkbox = grv.getElementsByTagName("input");
            //  var Checked = grv.rows[0].cells(0).getElementsByTagName("input")[0].checked;
            var Checked = checkbox[0].checked;
            for (var i = 0; i < checkbox.length; i++) {
                if (i > 0) {
                    if (checkbox[i].type == "checkbox") {
                        checkbox[i].checked = Checked;

                    }
                }
            }
            return true;
        }


        function uncheckedselectall(obj) {
            //  debugger
            var grv = document.getElementById("ctl00_CPH2_GrdCashLimit");
            //var checkbox = grv.getElementsByTagName("input");
            var checkbox = grv.getElementById("ctl00_CPH2_btnsave");
            var index = obj.parentElement.parentElement.rowIndex;

            if (grv.rows[index].cells[0].getElementsByTagName("input")[0].checked == false) {
                grv.rows[0].cells[0].getElementsByTagName("input")[0].checked = false
            }
        }


     
        function emptychk(sender, args) {
        //debugger
        var gridView = document.getElementById("<%=GrdCashLimit.ClientID %>");
        var checkBoxes = gridView.getElementsByTagName("input");
        //var checkBoxes = gridView.getElementById("<%=btnsave.ClientID %>");
            for (var i = 0; i < checkBoxes.length; i++) {
                if (checkBoxes[i].type == "checkbox" && checkBoxes[i].checked) {
                    args.IsValid = true;
                    return;
                }
            }
            args.IsValid = false;
        }

    </script>
    <fieldset>
        <div>
            <table width="100%" cecellpadding="0" cellspacing="10">
                <tr style="width: 100%">
                    <td class="smlheading" style="width:5%">
                        Branch:
                    </td>
                    <td style="width:15%">
                        <asp:DropDownList ID="ddlBranchName" runat="server" OnSelectedIndexChanged="ddlBranchName_SelectedIndexChanged"
                            AutoPostBack="true" Width="100%">
                        </asp:DropDownList>
                    </td>
                    <td nowrap class="smlheading" style="width:10%">
                        Billing Customer :
                    </td>
                    <td style="width:15%">
                        <asp:DropDownList ID="ddlBilltocustomer" runat="server" OnSelectedIndexChanged="ddlBilltocustomer_SelectedIndexChanged"
                            AutoPostBack="true" Width="100%" OnDataBound="ddlBilltocustomer_DataBound" style="margin-left:0px">
                        </asp:DropDownList>
                    </td>
                     <td class="smlheading" style="width:5%">
                        Customer :
                    </td>
                    <td style="width:15%">
                        <asp:DropDownList ID="ddlCustomerName" runat="server" AutoPostBack="true" Width="100%"
                            OnDataBound="ddlCustomerName_DataBound" style="margin-left:0px">
                        </asp:DropDownList>
                    </td>
                     <td class="smlheading" style="width:5%">
                        StopName:
                    </td>
                    <td style="width:11%">
                        <asp:TextBox ID="txtstop" runat="server" Width="100%"></asp:TextBox>
                    </td>
                    <td style="width: 121px">
                        <asp:Button ID="btnsearch" runat="server" Text="Search" OnClick="btnsearch_Click" CausesValidation="false"/>
                    </td>
                </tr>
              
              <%--<%--  <tr>
                    <%--     <td>Route:</td>
                <td>
                    <asp:DropDownList ID="ddlRoute" runat="server"  AutoPostBack="true"></asp:DropDownList></td>
                   
                </tr>--%>
                <tr>
                    <td>
                        <asp:Label ID="lblapproved" runat="server" Text="Label" Visible="false" Width="130%"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <div>
            <table cellspacing="10" cellpadding="0" border="0" width="100%">
                <tr>
                    <td>
                        <asp:GridView ID="GrdCashLimit" EmptyDataText="No Record Found" runat="server" AutoGenerateColumns="False"
                            Width="100%" AllowSorting="True" AllowPaging="true" OnPageIndexChanging="GrdCashLimit_PageIndexChanging"
                            OnSorting="GrdCashLimit_Sorting" PageSize="100">
                            <HeaderStyle Font-Bold="True" />
                            <PagerStyle CssClass="pagination-ys" />
                            <Columns>
                                <%--<asp:TemplateField HeaderText="Sr.No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblsrId" runat="server" Text='<%#Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                <asp:TemplateField>
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="3%"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="Center" Width="3%"></ItemStyle>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkboxSelectAll" runat="server" Text="SelectAll" ForeColor="#337ab7"
                                            onclick="CheckAll()" CssClass="normalTextBigBold" />
                                    </HeaderTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="3%" VerticalAlign="Middle" />
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkchild" runat="server" onclick="uncheckedselectall(this)" />
                                        <asp:Label ID="lbllimitid" runat="server" Text='<%# Bind("ID") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Branch Name" HeaderStyle-CssClass="normalTextBigBold"
                                    SortExpression="branchname">
                                    <ItemTemplate>
                                        <asp:Label ID="lblbranchname" runat="server" Text='<%# Bind("branchname") %>' Font-Size="X-Small"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle ForeColor="#337AB7" Width="3%" />
                                    <ItemStyle Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="BilltoCustomer" HeaderStyle-CssClass="normalTextBigBold" SortExpression="billtocustomer">
                                    <ItemTemplate>
                                        <asp:Label ID="lblbilltocustomer" runat="server" Text='<%# Bind("billtocustomer") %>'
                                            Font-Size="X-Small"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle ForeColor="#337AB7" Width="3%" />
                                    <ItemStyle Width="3%" Wrap="False" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Customer Name" HeaderStyle-CssClass="normalTextBigBold" SortExpression="customername">
                                    <ItemTemplate>
                                        <asp:Label ID="lblcustomername" runat="server" Text='<%# Bind("customername") %>'
                                            Font-Size="X-Small"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle ForeColor="#337AB7" Width="3%" />
                                    <ItemStyle Width="3%" Wrap="False" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Stop Name" HeaderStyle-CssClass="normalTextBigBold" SortExpression="stopname">
                                    <ItemTemplate>
                                        <asp:Label ID="lblstopname" runat="server" Text='<%# Bind("stopname") %>' Font-Size="X-Small"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle ForeColor="#337AB7" Width="3%" />
                                    <ItemStyle Width="3%" Wrap="False" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="OLD CashLimit" HeaderStyle-CssClass="normalTextBigBold" SortExpression="OLDCashLimit">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOLDCashLimit" runat="server" Text='<%# Bind("OLDCashLimit") %>'
                                            Font-Size="X-Small"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle ForeColor="#337AB7" Width="3%" />
                                    <ItemStyle Width="3%" Wrap="False" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="New CashLimit" HeaderStyle-CssClass="normalTextBigBold" SortExpression="NewCashLimit">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNewCashLimit" runat="server" Text='<%# Bind("NewCashLimit") %>'
                                            Font-Size="X-Small"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle ForeColor="#337AB7" Width="3%" />
                                    <ItemStyle Width="3%" Wrap="False" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Effective From" HeaderStyle-CssClass="normalTextBigBold" SortExpression="EffectiveFrom">
                                    <ItemTemplate>
                                       <%-- <asp:Label ID="lblEffectiveFrom" runat="server" Text='<%# Bind("EffectiveFrom"),"{0:dd mm yyyy}" %>'
                                            Font-Size="X-Small"></asp:Label>--%>
                                             <asp:Label ID="lblEffectiveFrom" runat="server" Text='<%# Bind("EffectiveFrom") %>'
                                            Font-Size="X-Small"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle ForeColor="#337AB7" Width="3%" />
                                    <ItemStyle Width="3%" Wrap="False" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="IsApproved" HeaderStyle-CssClass="normalTextBigBold" SortExpression="IsApproved">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIsApproved" runat="server" Text='<%# Bind("IsApproved") %>' Font-Size="X-Small"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle ForeColor="#337AB7" Width="3%" />
                                    <ItemStyle Width="3%" Wrap="False" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:CustomValidator ID="CustomValidator1" runat="server" ErrorMessage="Please select at least one record from grid." Font-Size="Smaller"
    ClientValidationFunction="emptychk" ForeColor="Red"></asp:CustomValidator>
                    </td>
                </tr>
            </table>
        </div>
        <div>
            <table width="100%">
                <tr>
                    <td width="10%">
                        <div id="divcancel">
                            <asp:Button ID="btncancel" runat="server" Text="Cancel" 
                                onclick="btncancel_Click" CausesValidation="false"/>
                        </div>
                    </td>
                    <td>
                        <div id="divsave">
                            <asp:Button ID="btnsave" runat="server" Text="Approve" OnClick="btnsave_Click" Width="7%" />
                        </div>
                    </td>
                </tr>
            </table>
        </div>
    </fieldset>
</asp:Content>
