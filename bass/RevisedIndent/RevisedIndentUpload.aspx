<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="RevisedIndentUpload.aspx.vb" Inherits="RevisedIndent_RevisedIndentUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <script type="text/javascript">
        var TotalChkBx;
        var Counter;
        function HeaderClick(CheckBox) {
            //Get target base & child control.
            var TargetBaseControl = document.getElementById('<%= grvNonProIndent.ClientID %>');
            var TargetChildControl = "ChkIndent";

            //Get all the control of the type INPUT in the base control.
            var Inputs = TargetBaseControl.getElementsByTagName("input");

            //Checked/Unchecked all the checkBoxes in side the GridView.
            for (var n = 0; n < Inputs.length; ++n)
                if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf(TargetChildControl, 0) >= 0)
                    Inputs[n].checked = CheckBox.checked;
            //Reset Counter
            Counter = CheckBox.checked ? TotalChkBx : 0;
        }

        function ChildClick(CheckBox, HCheckBox) {
            //get target base & child control.
            var HeaderCheckBox = document.getElementById(HCheckBox);

            //Modifiy Counter;            
            if (CheckBox.checked && Counter < TotalChkBx)
                Counter++;
            else if (Counter > 0)
                Counter--;

            //Change state of the header CheckBox.
            if (Counter < TotalChkBx)
                HeaderCheckBox.checked = false;
            else if (Counter == TotalChkBx)
                HeaderCheckBox.checked = true;
        }

        function showWait() {
            //$get('UpdateProgress1').style.display = 'block';
            $get('divProgress').style.display = 'block';
        }

        var postbackControl = null;
        var parm = Sys.WebForms.PageRequestManager.getInstance();
        parm.add_beginRequest(BeginRequestHandler);
        parm.add_endRequest(EndRequestHandler);

        function BeginRequestHandler(sender, args) {
            postbackControl = args.get_postBackElement();
            postbackControl.disabled = true;
        }
        function EndRequestHandler(sender, args) {
            postbackControl.disabled = false;
            postbackControl = null;
        } 
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table cellspacing="0" cellpadding="0" width="100%" border="0" class="tan-border">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" Text="Upload Final Indent" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <div>
                    <table style="padding: 5px; font-size: 10px; width: 100%" border="0">
                        <tr style="width: 100%">
                            <td style="width: 100%">
                                <table cellspacing="0" cellpadding="0" style="background: url(hline.gif) repeat-x bottom #F2F2F2;
                                    padding: 8px 5px; border-bottom: 1px solid #ccc; width: 100%;">
                                    <tr style="width: 100%;">
                                        <td style="width: 30%">
                                            <asp:RadioButtonList ID="rdbltype" RepeatDirection="Horizontal" CssClass="normalTextSmallerBold"
                                                runat="server" AutoPostBack="true" Visible="false">
                                                <asp:ListItem Value="0" Selected="True">By Amount</asp:ListItem>
                                                <asp:ListItem Value="1">By Pieces</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                        <td style="width: 70%">
                                            <div>
                                                <asp:Label ID="Label1" runat="server" Text="Select Final Indent File : " Font-Size="10"
                                                    Font-Names="Cambria" Font-Bold="true" Style="vertical-align: middle"></asp:Label>
                                                &nbsp;&nbsp;
                                                <asp:FileUpload ID="txtFilePath" runat="server" Style="vertical-align: middle"></asp:FileUpload>
                                                &nbsp;&nbsp;
                                                <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click"
                                                    Style="vertical-align: middle" />
                                                <asp:Label ID="lblUploadWait" runat="server" Text="Please wait upload is in process...."
                                                    Visible="false"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%">
                    <tr align="center">
                        <td>
                            <asp:Label ID="Label2totalcount" runat="server" Font-Size="13" Font-Names="Cambria"
                                ForeColor="Green" Text="Total records:" Font-Bold="true"></asp:Label>
                            <asp:Label ID="LblTotalRecord" runat="server" Text="" Font-Size="13" Font-Names="Cambria"
                                ForeColor="Red" Font-Bold="true"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Label ID="Labelnonprocount" runat="server" Font-Size="13" Font-Names="Cambria"
                                ForeColor="Green" Text="Non Problematic Record :" Font-Bold="true"></asp:Label>
                            <asp:Label ID="LblNonProblematicRecord" runat="server" Text="" Font-Size="13" Font-Names="Cambria"
                                ForeColor="Red" Font-Bold="true"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Label ID="Labelprobcount" runat="server" Font-Size="13" Font-Names="Cambria"
                                ForeColor="Green" Text="problematic Record :" Font-Bold="true"></asp:Label><asp:Label
                                    ID="LblProblematicRecord" runat="server" Text="" Font-Size="13" Font-Names="Cambria"
                                    ForeColor="Red" Font-Bold="true"></asp:Label>
                        </td>
                    </tr>
                </table>
                <table width="100%">
                    <tr align="center">
                        <td>
                            <asp:Label ID="Lblmsg" runat="server" Text="" Font-Size="15" Font-Names="Cambria"
                                Font-Bold="true"></asp:Label>
                        </td>
                    </tr>
                </table>
                <div style="width: 1140px; height: 500px; overflow: scroll; background-color: #ffffff">
                    <div style="width: 100%; font-size: medium; font-weight: bold">
                        <asp:Label Text="Problematic Indent Details :" ID="lblProIndent" runat="server"></asp:Label>
                    </div>
                    <asp:GridView ID="grvExcelData" runat="server" Width="100%" HeaderStyle-ForeColor="#ffffff"
                        Font-Size="X-Small" HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="True"
                        BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderColor="#ffffff"
                        AutoGenerateColumns="false" OnRowDataBound="grvExcelData_RowDataBound">
                        <HeaderStyle Font-Bold="True" CssClass="grid-header" Font-Size="X-Small" Width="100px">
                        </HeaderStyle>
                        <AlternatingRowStyle CssClass="grid-alternate-item" Font-Size="X-Small" Width="100px"
                            Wrap="true" />
                        <Columns>
                            <asp:TemplateField HeaderText="Error/Message">
                                <ItemStyle HorizontalAlign="Left" Width="150px" Wrap="true" />
                                <ItemTemplate>
                                    <asp:Label ID="Label1" ForeColor="Red" runat="server" Text='<%# Bind("ProblemIDs") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Indent ID" Visible="false">
                                <ItemStyle HorizontalAlign="Left" Width="100px" Wrap="true" />
                                <ItemTemplate>
                                    <asp:Label ID="lblrevisedIndent" runat="server" Text='<%# Bind("Revindentid") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ATM ID">
                                <ItemStyle HorizontalAlign="Left" Width="100px" Wrap="true" />
                                <ItemTemplate>
                                    <asp:Label ID="Lblcustatmnumber" runat="server" Text='<%# Bind("custatmnumber") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Replenishmentdate Date">
                                <ItemStyle HorizontalAlign="Left" Width="60px" Wrap="true" />
                                <ItemTemplate>
                                    <asp:Label ID="LblIndentdate" runat="server" Text='<%# Bind("replenishmentdate", "{0:MM/dd/yyyy}") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%-- <asp:TemplateField HeaderText="Repl. Date">
                                        <ItemStyle HorizontalAlign="Left" Width="60px" Wrap="true" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblReplenishmentDate" runat="server" Text='<%# Bind("ReplenishmentDate", "{0:MM/dd/yyyy}") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                            <%-- <asp:TemplateField HeaderText="Location">
                                        <ItemStyle HorizontalAlign="Left" Width="100px" Wrap="true" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblLocation" runat="server" Text='<%# Bind("Location") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                            <%--<asp:TemplateField HeaderText="Req. Amt">
                                        <ItemStyle HorizontalAlign="Right" Width="70px" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblRequestedAmount" runat="server" Text='<%# Bind("RequestedAmount","{0:#00}") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                            <%--  <asp:TemplateField HeaderText="Order No">
                                        <ItemStyle HorizontalAlign="Right" Width="60px" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblOrderNo" runat="server" Text='<%# Bind("OrderNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                            <%-- <asp:TemplateField HeaderText="Repl. Type">
                                        <ItemStyle HorizontalAlign="Left" Width="100px" Wrap="true" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblReplenishmentType" runat="server" Text='<%# Bind("ReplenishmentType") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="First 50">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofirstAmt50" runat="server" Text='<%# Bind("firstDeno50") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="First 100">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofirstAmt100" runat="server" Text='<%# Bind("firstDeno100") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="First 200">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofirstAmt200" runat="server" Text='<%# Bind("firstDeno200") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="First 500">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofirstAmt500" runat="server" Text='<%# Bind("firstDeno500") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="First 1000">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofirstAmt1000" runat="server" Text='<%# Bind("firstDeno1000") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="First 2000">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofirstAmt2000" runat="server" Text='<%# Bind("firstDeno2000") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="TotalFirstIndentAmount">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblTotalfirstIndent" runat="server" Text='<%# Bind("TotalfirstIndent","{0:#00}") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Final 50">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofinalAmt50" runat="server" Text='<%# Bind("FinalDeno50") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Final 100">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofinalAmt100" runat="server" Text='<%# Bind("FinalDeno100") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Final 200">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofinalAmt200" runat="server" Text='<%# Bind("FinalDeno200") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Final 500">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofinalAmt500" runat="server" Text='<%# Bind("FinalDeno500") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Final 1000">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofianlAmt1000" runat="server" Text='<%# Bind("FinalDeno1000") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Final 2000">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofianlAmt2000" runat="server" Text='<%# Bind("FinalDeno2000") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="TotalFinalIndentAmount">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofianlAmt" runat="server" Text='<%# Bind("TotalFinalIndent","{0:#00}") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Replenishment Type">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="Lblreplenishmenttype" runat="server" Text='<%# Bind("replenishmenttype") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    <div align="center" style="height: 30px; width: 100%">
                    </div>
                    <div style="width: 100%; font-size: medium; font-weight: bold">
                        <asp:Label Text="Non Problematic Revised Indent Details :" ID="lblNonProIndent" runat="server"></asp:Label>
                        <asp:Label ID="lblOverwriteNofication" runat="server" Text="Please click on submit button to upload the below uploaded indent."
                            Visible="false"></asp:Label>
                    </div>
                    <asp:GridView ID="grvNonProIndent" runat="server" Width="100%" HeaderStyle-ForeColor="#ffffff"
                        Font-Size="X-Small" HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="True"
                        BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderColor="#ffffff"
                        AutoGenerateColumns="false" OnRowDataBound="grvNonProIndent_RowDataBound">
                        <HeaderStyle Font-Bold="True" CssClass="grid-header" Font-Size="X-Small" Width="100px">
                        </HeaderStyle>
                        <AlternatingRowStyle CssClass="grid-alternate-item" Font-Size="X-Small" />
                        <Columns>
                            <asp:TemplateField HeaderText="">
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkBxHeader" onclick="javascript:HeaderClick(this);" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="ChkIndent" Checked="true" AutoPostBack="False" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Indent ID" Visible="false">
                                <ItemStyle HorizontalAlign="Left" Width="100px" Wrap="true" />
                                <ItemTemplate>
                                    <asp:Label ID="lblIndent" runat="server" Text='<%# Bind("Revindentid") %>'></asp:Label>
                                    <%--<asp:Label ID="lblisGenerated" runat="server" Visible="false" Text='<%# Bind("isgenerated") %>'></asp:Label>--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Error/Message">
                                <ItemStyle HorizontalAlign="Left" Width="150px" Wrap="true" />
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%# Bind("ProblemIDs") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ATM ID">
                                <ItemStyle HorizontalAlign="Left" Width="100px" Wrap="true" />
                                <ItemTemplate>
                                    <asp:Label ID="Lblcustatmnumber" runat="server" Text='<%# Bind("custatmnumber") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Replenishmentdate Date">
                                <ItemStyle HorizontalAlign="Left" Width="60px" Wrap="true" />
                                <ItemTemplate>
                                    <asp:Label ID="LblIndentdate" runat="server" Text='<%# Bind("replenishmentdate", "{0:MM/dd/yyyy}") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%-- <asp:TemplateField HeaderText="Repl. Date">
                                        <ItemStyle HorizontalAlign="Left" Width="60px" Wrap="true" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblReplenishmentDate" runat="server" Text='<%# Bind("ReplenishmentDate", "{0:MM/dd/yyyy}") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                            <%--<asp:TemplateField HeaderText="Location">
                                        <ItemStyle HorizontalAlign="Left" Width="100px" Wrap="true" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblLocation" runat="server" Text='<%# Bind("Location") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                            <%--  <asp:TemplateField HeaderText="Req. Amt">
                                        <ItemStyle HorizontalAlign="Right" Width="70px" />
                                        <ItemStyle HorizontalAlign="Right" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblRequestedAmount" runat="server" Text='<%# Bind("RequestedAmount","{0:#00}") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                            <%--<asp:TemplateField HeaderText="Order No">
                                        <ItemStyle HorizontalAlign="Right" Width="60px" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblOrderNo" runat="server" Text='<%# Bind("OrderNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                            <%--  <asp:TemplateField HeaderText="Repl. Type">
                                        <ItemStyle HorizontalAlign="Left" Width="100px" Wrap="true" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblReplenishmentType" runat="server" Text='<%# Bind("ReplenishmentType") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="First 50">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofirstAmt50" runat="server" Text='<%# Bind("firstDeno50") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="First 100">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofirstAmt100" runat="server" Text='<%# Bind("firstDeno100") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="First 200">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofirstAmt200" runat="server" Text='<%# Bind("firstDeno200") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="First 500">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofirstAmt500" runat="server" Text='<%# Bind("firstDeno500") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="First 1000">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemStyle HorizontalAlign="Right" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofirstAmt1000" runat="server" Text='<%# Bind("firstDeno1000") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="First 2000">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemStyle HorizontalAlign="Right" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofirstAmt2000" runat="server" Text='<%# Bind("firstDeno2000") %>'></asp:Label>
                                    <%--,"{0:n}"--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="TotalFirstIndentAmount">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemStyle HorizontalAlign="Right" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenoTotalFirstAmt" runat="server" Text='<%# Bind("TotalfirstIndent","{0:#00}") %>'></asp:Label>
                                    <%--,"{0:n}"--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Final 50">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemStyle HorizontalAlign="Right" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofinalAmt50" runat="server" Text='<%# Bind("FinalDeno50") %>'></asp:Label>
                                    <%--,"{0:n}"--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Final 100">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemStyle HorizontalAlign="Right" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofinalAmt100" runat="server" Text='<%# Bind("FinalDeno100") %>'></asp:Label>
                                    <%--,"{0:n}"--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Final 200">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemStyle HorizontalAlign="Right" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofinalAmt200" runat="server" Text='<%# Bind("FinalDeno200") %>'></asp:Label>
                                    <%--,"{0:n}"--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Final 500">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemStyle HorizontalAlign="Right" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenoFinalAmt500" runat="server" Text='<%# Bind("FinalDeno500") %>'></asp:Label>
                                    <%--,"{0:n}"--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Final 1000">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemStyle HorizontalAlign="Right" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofianlAmt1000" runat="server" Text='<%# Bind("FinalDeno1000") %>'></asp:Label>
                                    <%--,"{0:n}"--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Final 2000">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemStyle HorizontalAlign="Right" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenofinalAmt2000" runat="server" Text='<%# Bind("FinalDeno2000") %>'></asp:Label>
                                    <%--,"{0:n}"--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="TotalFinalIndentAmount">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemStyle HorizontalAlign="Right" />
                                <ItemTemplate>
                                    <asp:Label ID="LblDenoTotalFinalAmt" runat="server" Text='<%# Bind("TotalFinalIndent","{0:#00}") %>'></asp:Label>
                                    <%--,"{0:n}"--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Replenishment Type">
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemStyle HorizontalAlign="Right" />
                                <ItemTemplate>
                                    <asp:Label ID="Lblreplenishmenttype" runat="server" Text='<%# Bind("replenishmenttype") %>'></asp:Label>
                                    <%--,"{0:n}"--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Button ID="BtnSubmit" runat="server" Text="Submitold" OnClientClick="Return this.disabled=true;"
                    OnClick="BtnSubmit_Click" Visible="false" />&nbsp;&nbsp;
                <asp:Button ID="btnOverWrite" runat="server" Text="Submit" Visible="True" />&nbsp;&nbsp;
                <input id="btnclose" accesskey="c" type="button" value="Cancel" runat="server">
            </td>
        </tr>
    </table>
</asp:Content>
