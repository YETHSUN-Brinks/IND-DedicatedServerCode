<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="IndentUpload.aspx.vb" Inherits="IndentUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <%--<title>Upload and Display Data From Claim File</title>--%>
    <script type="text/javascript">
        var TotalChkBx;
        var Counter;
        //            document.getElementById("BtnSubmit").onclick = function() {
        //                //disable
        //                this.disabled = true;

        //                //do some validation stuff
        //            }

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
    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel2">
        <ProgressTemplate>
            <div id="divProgress" style="height: 100%; width: 100%; position: fixed; _position: absolute;
                top: 0px; _top: expression(eval(document.body.scrollTop)); left: 0px; z-index: 1000;
                background-color: White; opacity: 0.8; -ms-filter: 'progid:DXImageTransform.Microsoft.Alpha(Opacity=50)';
                filter: alpha(opacity=70); float: left;">
                <div style="height: 150px; width: 190px; padding: auto 50px; margin: 150px auto;
                    opacity: 1.0">
                    <table width="100%">
                        <tr>
                            <td align="center">
                                <%-- <img src="../Images/loader.gif" alt="Please Wait..." />--%>
                                <img src="../Images/ajax-loader.gif" alt="Please Wait..." />
                                <br />
                                <br />
                                <b>Please wait........</b>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnUpload" />
            <%--<asp:PostBackTrigger ControlID="btnOverWrite" />--%>
        </Triggers>
        <ContentTemplate>
            <table cellspacing="0" cellpadding="0" width="100%" border="0" class="tan-border">
                <tr>
                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                        <asp:Label ID="lbltitle" Text="Upload Indent" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>--%>
                        <div>
                            <table style="padding: 5px; font-size: 10px; width: 100%" border="0">
                                <%-- <tr>
                                            <td class="style1" border="0">
                                                <strong>Please Select Excel file containg job details...</strong>
                                                <asp:Label ID="Label2" runat="server" Text="Upload Indent File" ForeColor="Blue"
                                                    Font-Size="13" Font-Names="Cambria" Font-Bold="true"></asp:Label>
                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            </td>
                                        </tr>--%>
                                <tr style="width: 100%">
                                    <td style="width: 100%">
                                        <table cellspacing="0" cellpadding="0" style="background: url(hline.gif) repeat-x bottom #F2F2F2;
                                            padding: 8px 5px; border-bottom: 1px solid #ccc; width: 100%;">
                                            <tr style="width: 100%;">
                                                <td style="width: 30%">
                                                    <asp:RadioButtonList ID="rdbltype" RepeatDirection="Horizontal" CssClass="normalTextSmallerBold"
                                                        runat="server" AutoPostBack="true">
                                                        <asp:ListItem Value="0" Selected="True">By Amount</asp:ListItem>
                                                        <asp:ListItem Value="1">By Pieces</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                                <td style="width: 70%">
                                                    <div>
                                                        <asp:Label ID="Label1" runat="server" Text="Select Indent File : " Font-Size="10"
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
                                    <asp:Label ID="Lblmsg" runat="server" Text="" Font-Size="15" Font-Names="Cambria"
                                        Font-Bold="true"></asp:Label>
                                </td>
                            </tr>
                        </table>
                        <%-- <table width="100%">
                                        <tr align="center">
                                            <td align="left">
                                                <asp:Label ID="LblTotalCount" runat="server" Text="Total Indent :" Font-Size="13"
                                                    Font-Names="Cambria" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>--%>
                        <div style="width: 1140px; height: 500px; overflow: scroll; background-color: #ffffff">
                            <div style="width: 100%; font-size: medium; font-weight: bold">
                                <asp:Label Text="Problematic Indent Details :" ID="lblProIndent" runat="server"></asp:Label>
                            </div>
                            <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnUpload" />
                            </Triggers>
                            <ContentTemplate>--%>
                            <asp:GridView ID="grvExcelData" runat="server" Width="100%" HeaderStyle-ForeColor="#ffffff"
                                Font-Size="X-Small" HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="True"
                                BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderColor="#ffffff"
                                OnRowDataBound="grvExcelData_RowDataBound" OnRowCreated="grvExcelData_RowCreated"
                                AutoGenerateColumns="false">
                                <HeaderStyle Font-Bold="True" CssClass="grid-header" Font-Size="X-Small" Width="100px">
                                </HeaderStyle>
                                <AlternatingRowStyle CssClass="grid-alternate-item" Font-Size="X-Small" Width="100px"
                                    Wrap="true" />
                                <Columns>
                                    <%-- <asp:TemplateField HeaderText="">
                                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                                            <HeaderTemplate>
                                                                <asp:CheckBox ID="chkBxHeader" onclick="javascript:HeaderClick(this);" runat="server" />
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:CheckBox runat="server" ID="ChkIndent" AutoPostBack="False" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>
                                    <%--  <asp:TemplateField HeaderText="Sr No.">
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>
                                    <asp:TemplateField HeaderText="Error/Message">
                                        <ItemStyle HorizontalAlign="Left" Width="150px" Wrap="true" />
                                        <ItemTemplate>
                                            <asp:Label ID="Label1" ForeColor="Red" runat="server" Text='<%# Bind("ProblemIDs") %>'></asp:Label>
                                        </ItemTemplate>
                                        <%--<ItemStyle ForeColor="Red" />--%>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Indent ID" Visible="false">
                                        <ItemStyle HorizontalAlign="Left" Width="100px" Wrap="true" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblIndent" runat="server" Text='<%# Bind("indentid") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ATM ID">
                                        <ItemStyle HorizontalAlign="Left" Width="100px" Wrap="true" />
                                        <ItemTemplate>
                                            <asp:Label ID="Lblcustatmnumber" runat="server" Text='<%# Bind("CustAtmNumber") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Indent Date">
                                        <ItemStyle HorizontalAlign="Left" Width="60px" Wrap="true" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblIndentdate" runat="server" Text='<%# Bind("IndentDate", "{0:MM/dd/yyyy}") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Repl. Date">
                                        <ItemStyle HorizontalAlign="Left" Width="60px" Wrap="true" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblReplenishmentDate" runat="server" Text='<%# Bind("ReplenishmentDate", "{0:MM/dd/yyyy}") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Location">
                                        <ItemStyle HorizontalAlign="Left" Width="100px" Wrap="true" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblLocation" runat="server" Text='<%# Bind("Location") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Req. Amt">
                                        <ItemStyle HorizontalAlign="Right" Width="70px" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblRequestedAmount" runat="server" Text='<%# Bind("RequestedAmount","{0:#00}") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Order No">
                                        <ItemStyle HorizontalAlign="Right" Width="60px" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblOrderNo" runat="server" Text='<%# Bind("OrderNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Repl. Type">
                                        <ItemStyle HorizontalAlign="Left" Width="100px" Wrap="true" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblReplenishmentType" runat="server" Text='<%# Bind("ReplenishmentType") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="50">
                                        <ItemStyle HorizontalAlign="Right" Width="60px" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblDenoAmt50" runat="server" Text='<%# Bind("DenoAmt50") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="100">
                                        <ItemStyle HorizontalAlign="Right" Width="60px" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblDenoAmt100" runat="server" Text='<%# Bind("DenoAmt100") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="200">
                                        <ItemStyle HorizontalAlign="Right" Width="60px" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblDenoAmt200" runat="server" Text='<%# Bind("DenoAmt200") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="500">
                                        <ItemStyle HorizontalAlign="Right" Width="60px" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblDenoAmt500" runat="server" Text='<%# Bind("DenoAmt500") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="1000">
                                        <ItemStyle HorizontalAlign="Right" Width="60px" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblDenoAmt1000" runat="server" Text='<%# Bind("DenoAmt1000") %>'></asp:Label>
                                            <%--,"{0:n}"--%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="2000">
                                        <ItemStyle HorizontalAlign="Right" Width="60px" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblDenoAmt2000" runat="server" Text='<%# Bind("DenoAmt2000") %>'></asp:Label>
                                            <%--,"{0:n}"--%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%-- <asp:TemplateField HeaderText="IsHitoricalData">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblHitoricalData" runat="server" Text='<%# Bind("HitoricalData") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>
                                    <%--<asp:TemplateField HeaderText="IsDuplicateData">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblDuplicateData" runat="server" Text='<%# Bind("isDuplicate") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="IsAtmNotExist">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblCustAtmNotExist" runat="server" Text='<%# Bind("isProblemetic") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>
                                </Columns>
                            </asp:GridView>
                            <div align="center" style="height: 30px; width: 100%">
                            </div>
                            <%--<div align="center" width="100%" height="60px">
                                                    <asp:Button ID="btnOverWrite" runat="server" Text="Overwrite" Height="27px" Width="81px" />&nbsp;&nbsp;
                                                     <asp:Button ID="btnAddAsNew" runat="server" Text="Insert New" Height="27px" Width="81px" />
                                                </div>
                                                <div align="center" style="height: 30px; width: 100%">
                                                </div>--%>
                            <%--<asp:Button ID="btnDuplicate" runat="server" Text="Cancel" Height="27px" Width="83px"
                                                        OnClick="BtnCancel_Click" />--%>
                            <%-- <asp:Button ID="Button3" runat="server" Text="View Claims" Height="27px" Width="90px"
                            Enabled="false" OnClick="btnView_Click" />--%>
                            <div style="width: 100%; font-size: medium; font-weight: bold">
                                <asp:Label Text="Non Problematic Indent Details :" ID="lblNonProIndent" runat="server"></asp:Label>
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
                                            <asp:Label ID="lblIndent" runat="server" Text='<%# Bind("indentid") %>'></asp:Label>
                                            <asp:Label ID="lblisGenerated" runat="server" Visible="false" Text='<%# Bind("isgenerated") %>'></asp:Label>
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
                                            <asp:Label ID="Lblcustatmnumber" runat="server" Text='<%# Bind("CustAtmNumber") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Indent Date">
                                        <ItemStyle HorizontalAlign="Left" Width="60px" Wrap="true" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblIndentdate" runat="server" Text='<%# Bind("IndentDate", "{0:MM/dd/yyyy}") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Repl. Date">
                                        <ItemStyle HorizontalAlign="Left" Width="60px" Wrap="true" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblReplenishmentDate" runat="server" Text='<%# Bind("ReplenishmentDate", "{0:MM/dd/yyyy}") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Location">
                                        <ItemStyle HorizontalAlign="Left" Width="100px" Wrap="true" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblLocation" runat="server" Text='<%# Bind("Location") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Req. Amt">
                                        <ItemStyle HorizontalAlign="Right" Width="70px" />
                                        <ItemStyle HorizontalAlign="Right" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblRequestedAmount" runat="server" Text='<%# Bind("RequestedAmount","{0:#00}") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Order No">
                                        <ItemStyle HorizontalAlign="Right" Width="60px" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblOrderNo" runat="server" Text='<%# Bind("OrderNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Repl. Type">
                                        <ItemStyle HorizontalAlign="Left" Width="100px" Wrap="true" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblReplenishmentType" runat="server" Text='<%# Bind("ReplenishmentType") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="50">
                                        <ItemStyle HorizontalAlign="Right" Width="60px" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblDenoAmt50" runat="server" Text='<%# Bind("DenoAmt50") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="100">
                                        <ItemStyle HorizontalAlign="Right" Width="60px" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblDenoAmt100" runat="server" Text='<%# Bind("DenoAmt100") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="200">
                                        <ItemStyle HorizontalAlign="Right" Width="60px" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblDenoAmt200" runat="server" Text='<%# Bind("DenoAmt200") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="500">
                                        <ItemStyle HorizontalAlign="Right" Width="60px" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblDenoAmt500" runat="server" Text='<%# Bind("DenoAmt500") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="1000">
                                        <ItemStyle HorizontalAlign="Right" Width="60px" />
                                        <ItemStyle HorizontalAlign="Right" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblDenoAmt1000" runat="server" Text='<%# Bind("DenoAmt1000") %>'></asp:Label>
                                            <%--,"{0:n}"--%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="2000">
                                        <ItemStyle HorizontalAlign="Right" Width="60px" />
                                        <ItemStyle HorizontalAlign="Right" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblDenoAmt2000" runat="server" Text='<%# Bind("DenoAmt2000") %>'></asp:Label>
                                            <%--,"{0:n}"--%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%-- <asp:TemplateField HeaderText="IsHitoricalData">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblHitoricalData" runat="server" Text='<%# Bind("HitoricalData") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>
                                    <%--<asp:TemplateField HeaderText="IsDuplicateData">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblDuplicateData" runat="server" Text='<%# Bind("isDuplicate") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="IsAtmNotExist">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblCustAtmNotExist" runat="server" Text='<%# Bind("isProblemetic") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>
                                </Columns>
                            </asp:GridView>
                            <%--    <asp:GridView ID="GridSummary" runat="server" SkinID="gvSkin" AllowSorting="False"
                                                    Visible="false" AutoGenerateColumns="False" BackColor="White" BorderColor="#999999"
                                                    Width="350px" ShowHeader="false" BorderStyle="None" BorderWidth="0px" CellPadding="3"
                                                    GridLines="None" Font-Names="Arial">
                                                    <Columns>
                                                        <asp:TemplateField>
                                                            <ItemTemplate>
                                                                <asp:Label ID="Label1" runat="server" Text='<%# Bind("UploadStatus")  %>' Font-Size="13"
                                                                    Font-Names="Cambria" Font-Bold="true"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="ATM ID">
                                                            <ItemTemplate>
                                                                <asp:Label ID="Lblcustatmnumber" runat="server" Text='<%# Bind("ClaimCount") %>'
                                                                    Font-Size="13" Font-Names="Cambria" Font-Bold="true"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>--%>
                            <%--</ContentTemplate>
                        </asp:UpdatePanel>--%>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Button ID="BtnSubmit" runat="server" Text="Submitold" OnClientClick="Return this.disabled=true;"
                            OnClick="BtnSubmit_Click" Visible="false" />&nbsp;&nbsp;
                        <asp:Button ID="btnOverWrite" runat="server" Text="Submit" Visible="True" />&nbsp;&nbsp;
                        <input id="btnclose" accesskey="c" type="button" value="Cancel" runat="server">
                        <%-- <asp:Button ID="btnView" runat="server" Text="View Claims" Height="27px" Width="90px"
                                Enabled="false" />--%>
                    </td>
                </tr>
            </table>
            <%--</div>--%>
        </ContentTemplate>
    </asp:UpdatePanel>
    <%--</td> </tr> </table>--%>
</asp:Content>
