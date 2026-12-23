<%@ Page Title="" Language="C#" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="true"
    CodeFile="ResendOTP.aspx.cs" Inherits="OTP_ResendOTP" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript">
        $("[src*=plus]").live("click", function () {
            $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>")
            $(this).attr("src", "../Images/minus.png");
        });
        $("[src*=minus]").live("click", function () {
            $(this).attr("src", "../Images/plusnew.png");
            $(this).closest("tr").next().remove();
        });

        function formatDate(date) {
            var d = new Date(date),
        month = '' + (d.getMonth() + 1),
        day = '' + d.getDate(),
        year = d.getFullYear();

            if (month.length < 2) month = '0' + month;
            if (day.length < 2) day = '0' + day;

            return [year, month, day].join('-');
        }

        var popUpObj;
        function showModalPopUp(MobileNo, StopName, Type, dailyrunstopid) {
          
            var txtdate = document.getElementById("<%=txtdate.ClientID%>").value;
           
                popUpObj = window.open("OTPDetailPopUp.aspx?MobileNo=" + MobileNo + "&RunDate=" + txtdate + "&StopName=" + StopName + "&Type=" + Type + "&dailyrunstopid=" + dailyrunstopid,
                        "ModalPopUp",
                        "toolbar=no," +
                        "scrollbars=no," +
                        "location=no," +
                        "statusbar=no," +
                        "menubar=no," +
                        "resizable=0," +
                        "width=1200," +
                        "height=250," +
                        "left = 100," +
                        "top=100"
                        );
           
            popUpObj.focus();
            //LoadModalDiv();
        }

        //        function LoadModalDiv() {
        //            var bcgDiv = document.getElementById("divBackground");
        //            bcgDiv.style.display = "block";
        //        }

        //        function HideModalDiv() {
        //            var bcgDiv = document.getElementById("divBackground");
        //            bcgDiv.style.display = "none";
        //        }

        function Validate() {
            var txtdate = document.getElementById("<%=txtdate.ClientID%>").value;

            if (txtdate == "") {
                alert('Please Enter Date');
                document.getElementById("<%=txtdate.ClientID%>").focus();
                return false;
            }
            return true;
        }
    </script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="35%">
                            Branch :
                        </td>
                        <td class="smlheading" valign="top" width="35%">
                            Route No :
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Date :
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="35%">
                            <asp:DropDownList ID="ddlBranch" runat="server" CssClass="fr2" Width="90%" AutoPostBack="true"
                                OnSelectedIndexChanged="ddlBranch_SelectedIndexChanged">
                            </asp:DropDownList>
                        </td>
                        <td valign="top" align="left" width="35%">
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlRouteNo" runat="server" CssClass="fr2" Width="90%" AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlRouteNo_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlRouteNo" EventName="SelectedIndexChanged" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td width="20%" class="smlheading" valign="top">
                            <asp:TextBox ID="txtdate" runat="server" CssClass="fr2" Width="125px" MaxLength="10"> </asp:TextBox>
                            <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txtdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="Dynamic"> </asp:RegularExpressionValidator>
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                        </td>
                    </tr>
                    <tr>
                        <td class="smlheading" valign="top" width="35%">
                            Billing Customer :
                        </td>
                        <td class="smlheading" valign="top" width="35%">
                            Service Customer :
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Stop Name :
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="35%">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlBillingcust" runat="server" CssClass="fr2" Width="90%" AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlBillingcust_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlBillingcust" EventName="SelectedIndexChanged" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td valign="top" align="left" width="35%">
                            <asp:UpdatePanel ID="UpdatePanelddlCustomer" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlservicecust" runat="server" CssClass="fr2" Width="90%">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td valign="top" align="left" width="20%">
                            <asp:TextBox ID="txtstopname" runat="server" CssClass="fr2" Width="125px" MaxLength="10"> </asp:TextBox>
                        </td>
                        <td class="smlheading" valign="top" width="100%">
                            <asp:ImageButton runat="server" ID="ibsearch" AccessKey="S" ImageUrl="../images/search1.gif"
                                AlternateText="Search" OnClick="ibsearch_Click" OnClientClick="javascript:return Validate()">
                            </asp:ImageButton>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <div style="width: 100%; background: white; overflow: auto">
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:GridView ID="grdParent" Width="100%" HeaderStyle-BackColor="#eeeeee" EnableViewState="True"
                                            ShowFooter="true" AutoGenerateColumns="False" GridLines="None" CellPadding="2"
                                            ShowHeaderWhenEmpty="true" CellSpacing="0" Font-Names="verdana" BorderWidth="1px"
                                            AllowSorting="True" BorderColor="#ffffff" runat="server" OnRowDataBound="grdParent_RowDataBound"
                                            OnRowCommand="grdParent_RowCommand">
                                            <HeaderStyle Font-Bold="True" Width="80px" BorderColor="Black" CssClass="grid-header" />
                                            <PagerStyle CssClass="smlheading"></PagerStyle>
                                            <RowStyle BackColor="White" Font-Italic="true" />
                                            <AlternatingRowStyle BackColor="LightGoldenrodYellow" Font-Italic="true" />
                                            <EmptyDataTemplate>
                                                <asp:Label ID="Label3" runat="server" Text="There is not Record"></asp:Label>
                                            </EmptyDataTemplate>
                                            <Columns>
                                                <asp:TemplateField HeaderText="" Visible="false">
                                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                        CssClass="grid-header" Width="0%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="20%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBranchid" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("branchid") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="" Visible="false">
                                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                        CssClass="grid-header" Width="0%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="20%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblrouteID" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("routeID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="" Visible="false">
                                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                        CssClass="grid-header" Width="0%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="20%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblbilltocustomerid" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("billtocustomerid") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="" Visible="false">
                                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                        CssClass="grid-header" Width="0%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="20%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblcustomerid" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("customerid") %>'></asp:Label>
                                                        <asp:Label ID="lbldailyrunstopid" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("dailyrunstopid") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <img alt="" style="cursor: pointer" src="../Images/plusnew.png" />
                                                        <asp:Panel ID="pnlOrders" runat="server" Style="display: none">
                                                            <asp:GridView ID="gvChild" runat="server" AutoGenerateColumns="false" Width="100%"
                                                                HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" BorderColor="#ffffff"
                                                                GridLines="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="1px"
                                                                AllowSorting="True" OnRowCommand="gvChild_RowCommand">
                                                                <HeaderStyle Font-Bold="True" Width="80px" BorderColor="Black" CssClass="grid-header" />
                                                                <PagerStyle CssClass="smlheading"></PagerStyle>
                                                                <RowStyle BackColor="White" Font-Italic="true" />
                                                                <AlternatingRowStyle BackColor="LightGoldenrodYellow" Font-Italic="true" />
                                                                <EmptyDataTemplate>
                                                                    <asp:Label ID="Label3" runat="server" Text="There is not Record"></asp:Label>
                                                                </EmptyDataTemplate>
                                                                <Columns>
                                                                    <asp:TemplateField>
                                                                        <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                            CssClass="grid-header" Width="5%" VerticalAlign="Middle"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item">
                                                                        </ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:ImageButton ID="btnSendSMS" runat="server" ToolTip="Send SMS" ImageUrl="~/Images/sms2.png"
                                                                                Style="border-width: 0px; height: 30px; width: 30px;" CommandArgument='<%#Eval("MobileNo") + ";" +Eval("StopName")%>'
                                                                                CommandName="SendSMS" OnClientClick="return confirm('Are you sure you want to send OTP via SMS?');" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField>
                                                                        <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                            CssClass="grid-header" Width="5%" VerticalAlign="Middle"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item">
                                                                        </ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:ImageButton ID="btnSendEmail" runat="server" ToolTip="Send Email" ImageUrl="~/Images/email.png"
                                                                                Style="border-width: 0px; height: 30px; width: 30px;" CommandArgument='<%#Eval("EmailId") + ";" +Eval("StopName")%>'
                                                                                CommandName="SendEmail" OnClientClick="return confirm('Are you sure you want to send OTP via Email?');" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField>
                                                                        <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                            CssClass="grid-header" Width="5%" VerticalAlign="Middle"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item">
                                                                        </ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:ImageButton ID="btnSMSEmail" runat="server" ToolTip="Send Email & SMS" ImageUrl="~/Images/smsemail.png"
                                                                                Style="border-width: 0px; height: 30px; width: 30px;" CommandArgument='<%#Eval("MobileNo") + ";" +Eval("EmailId") + ";" +Eval("StopName")%>'
                                                                                CommandName="SendEmailSMS" OnClientClick="return confirm('Are you sure you want to send OTP via Email/SMS?');" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField>
                                                                        <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                            CssClass="grid-header" Width="5%" VerticalAlign="Middle"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item">
                                                                        </ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:ImageButton ID="btnViewDetail" runat="server" ToolTip="View Detail of OTP Send via SMS"
                                                                                ImageUrl="~/Images/Detail.png" Style="border-width: 0px; height: 30px; width: 30px;"
                                                                                OnClientClick='<%# string.Format("showModalPopUp({0}, \"{1}\", \"{2}\",\"{3}\");", Eval("MobileNo"), Eval("StopName"), "Child", Eval("Dailyrunstopid")) %>' />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Person Name">
                                                                        <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                            CssClass="grid-header" Width="30%" VerticalAlign="Middle"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                                                        </ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblPersonName" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("PersonName") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Mobile No">
                                                                        <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                            CssClass="grid-header" Width="15%" VerticalAlign="Middle"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                                                        </ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblMobileNo" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("MobileNo") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Email ID">
                                                                        <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                            CssClass="grid-header" Width="35%" VerticalAlign="Middle"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                                                        </ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblEmailID" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("EmailId") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </asp:Panel>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                        CssClass="grid-header" Width="3%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="5%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="btnSendSMS" runat="server" ToolTip="Send SMS" ImageUrl="~/Images/sms2.png"
                                                            Style="border-width: 0px; height: 30px; width: 30px;" CommandArgument='<%#Eval("StopName") %>'
                                                            CommandName="SendSMS" OnClientClick="return confirm('Are you sure you want to send OTP via SMS?');" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                        CssClass="grid-header" Width="3%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="5%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="btnSendEmail" runat="server" ToolTip="Send Email" ImageUrl="~/Images/email.png"
                                                            Style="border-width: 0px; height: 30px; width: 30px;" CommandArgument='<%#Eval("StopName") %>'
                                                            CommandName="SendEmail" OnClientClick="return confirm('Are you sure you want to send OTP via Email?');" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                        CssClass="grid-header" Width="3%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="5%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="btnSMSEmail" runat="server" ToolTip="Send Email & SMS" ImageUrl="~/Images/smsemail.png"
                                                            Style="border-width: 0px; height: 30px; width: 30px;" CommandArgument='<%#Eval("StopName") %>'
                                                            CommandName="SendEmailSMS" OnClientClick="return confirm('Are you sure you want to send OTP via Email/SMS?');" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                        CssClass="grid-header" Width="3%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="5%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="btnViewDetail" runat="server" ToolTip="View Detail of OTP Send via SMS"
                                                            ImageUrl="~/Images/Detail.png" Style="border-width: 0px; height: 30px; width: 30px;"
                                                            OnClientClick='<%# string.Format("showModalPopUp({0}, \"{1}\", \"{2}\",\"{3}\");", Eval("routeno"), Eval("StopName"),"Parent",Eval("dailyrunstopid")) %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Route No">
                                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                        CssClass="grid-header" Width="3%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRouteNo" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("routeno") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Branch Name">
                                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                        CssClass="grid-header" Width="10%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBranchName" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("BranchName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Bill To Customer">
                                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                        CssClass="grid-header" Width="17%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="20%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbBillToCustomer" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("BillToCustomer") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Service Customer">
                                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                        CssClass="grid-header" Width="17%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="20%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblServiceCustomer" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("ServiceCustomer") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Stop Name">
                                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                        CssClass="grid-header" Width="8%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStopName" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("StopName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Stop Desc">
                                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                        CssClass="grid-header" Width="33%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="26%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStopDesc" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("StopDesc") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="OTP">
                                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                        CssClass="grid-header" Width="33%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="26%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblotpnumber" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("OTP_NUMBER") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                  <asp:TemplateField HeaderText="Addedon">
                                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                        CssClass="grid-header" Width="33%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="26%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbladdedon" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("addedon") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                        <asp:UpdateProgress ID="UpdateProgress2" DynamicLayout="true" runat="server">
                                            <ProgressTemplate>
                                                <div class="modal">
                                                    <div class="center1">
                                                        <asp:Image ID="imgProgress1" ImageUrl="~/Images/progress2.gif" runat="server" />
                                                    </div>
                                                </div>
                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ibsearch" EventName="Click" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <%--<div id="divBackground" style="position: fixed; z-index: 999; height: 100%; width: 100%;
        top: 0; left: 0; background-color: Black; filter: alpha(opacity=60); opacity: 0.6;
        -moz-opacity: 0.8; display: none">
    </div>--%>
</asp:Content>
