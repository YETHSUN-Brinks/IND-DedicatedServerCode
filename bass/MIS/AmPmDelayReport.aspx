<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.AmPmDelayReport" CodeFile="AmPmDelayReport.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        title="Home" href="../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;MIS&nbsp;</font>
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Stops
        Attended Report</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
    <script language="javascript">
        function cancelme(pageurl) {
            window.location.href = pageurl;
        }

        function validate() {
            if (CountCB("ckroutno") == 0) {
                alert("Please select atleast one route no")
                return false;
            }
            else {
                return true;
            }

        }

        function setReadOnly(chkVal, conName) {
            var textbox = document.getElementById("conName");

            textbox.readOnly = "readonly"; //readOnly is cese-sensitive
        }

        function HideTextBox(ddlId, no) {
            var ControlName = document.getElementById(ddlId.id);
            var textbox = document.getElementById(no);

            var symbol = ddlId.options[ddlId.selectedIndex].value

            if (symbol == 'All')  //it depends on which value Selection do u want to hide or show your textbox
            {

                if (no == 1) {
                    document.getElementById("ctl00_CPH2_txtamdelay").disabled = true;
                }
                if (no == 2) {
                    document.getElementById("ctl00_CPH2_txtpmdelay").disabled = true;
                }
                if (no == 3) {
                    document.getElementById("ctl00_CPH2_txtdutyhours").disabled = true;
                }
                if (no == 4) {
                    document.getElementById("ctl00_CPH2_txtot").disabled = true;
                }
            }
            else {
                if (no == 1) {
                    document.getElementById("ctl00_CPH2_txtamdelay").disabled = false;
                }
                if (no == 2) {
                    document.getElementById("ctl00_CPH2_txtpmdelay").disabled = false;
                }
                if (no == 3) {
                    document.getElementById("ctl00_CPH2_txtdutyhours").disabled = false;
                }
                if (no == 4) {
                    document.getElementById("ctl00_CPH2_txtot").disabled = false;
                }
            }
        }

        function ValidateModuleList(source, args) {
            var chkListModules = document.getElementById('<%= ckbranch.ClientID %>');
            var chkListinputs = chkListModules.getElementsByTagName("input");
            for (var i = 0; i < chkListinputs.length; i++) {
                if (chkListinputs[i].checked) {
                    args.IsValid = true;
                    return;
                }
            }
            args.IsValid = false;
        }
       
    </script>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <table cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td valign="top" align="left" style="width: 321px; height: 14px;">
                <span class="normalTextSmallerBold">Register Details<font color="red"> <b></b></font>
                </span>
            </td>
            <td valign="top" class="normalTextSmallerbold" style="height: 14px">
                <asp:RadioButton ID="rdbtnattendanceregister" runat="server" Text="Attendance Register"
                    GroupName="Register Type" AutoPostBack="true" Checked="true"></asp:RadioButton>
                <asp:RadioButton ID="rdbtnAmPmdelay" runat="server" Text="AM PM Delay Register" GroupName="Register Type"
                    AutoPostBack="true"></asp:RadioButton>
                <asp:RadioButton ID="rdbtnEmpattendance" runat="server" Text="Employee Attendance"
                    GroupName="Register Type" AutoPostBack="true"></asp:RadioButton>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" style="width: 321px">
                <span class="normalTextSmallerBold">Region<font color="red"> <b></b></font></span>
            </td>
            <td valign="middle" width="65%" bgcolor="#eeeeee">
                <div runat="server" id="Div2" style="border: 1px solid black; overflow: auto; position: static;
                    height: 140px; width: 780px; background-color: transparent;">
                    <asp:CheckBoxList runat="server" CssClass="normalTextSmaller" ID="chkzone" RepeatDirection="Horizontal"
                        DataValueField="zoneid" DataTextField="zonename" AutoPostBack="true" RepeatColumns="4">
                    </asp:CheckBoxList>
                </div>
            </td>
            <td valign="top" width="13%" bgcolor="#eeeeee">
                <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" AutoPostBack="true"
                    ID="chlallzone" onClick="javascript:SelectAll(this.checked,this.id,'chkzone');"
                    Text="Select All" />
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" style="width: 321px">
                <span class="normalTextSmallerBold">Branch<font color="red"><b></b></font></span>
            </td>
            <td valign="middle" width="65%">
                <div runat="server" id="Div1" style="border: 1px solid black; overflow: auto; position: static;
                    height: 140px; width: 780px; background-color: transparent;">
                    <asp:CheckBoxList ID="ckbranch" runat="server" CssClass="normalTextSmaller" RepeatDirection="Horizontal"
                        RepeatColumns="5" DataValueField="branchid" DataTextField="branchname" AutoPostBack="true">
                    </asp:CheckBoxList>
                </div>
                
            </td>
            <td valign="top" width="13%">
                <asp:CheckBox ID="chkallbillcst" AutoPostBack="true" runat="server" Text="Select All"
                    CssClass="normalTextSmallerBold" onclick="javascript:SelectAll(this.checked,this.id,'ckbranch');">
                </asp:CheckBox>
            </td>
        </tr>
        <tr id="rolltypeid" runat="server">
            <td valign="top" align="left" style="width: 321px; height: 14px;">
                <span class="normalTextSmallerBold">Employee Role<font color="red"> <b></b></font>
                </span>
            </td>
            <td valign="top" class="normalTextSmallerbold" colspan="2" style="height: 14px" bgcolor="#eeeeee">
                <asp:RadioButton ID="rdbtnAll" runat="server" Text="ALL" GroupName="role Type" AutoPostBack="true"
                    Checked="true"></asp:RadioButton>
                <asp:RadioButton ID="rdbtnOnrole" runat="server" Text="On Roll" GroupName="role Type"
                    AutoPostBack="true"></asp:RadioButton>
                <asp:RadioButton ID="rdbtnoffrole" runat="server" Text="Off Roll" GroupName="role Type"
                    AutoPostBack="true"></asp:RadioButton>
            </td>
            
        </tr>
        <tr id="Tr1" runat="server">
            <td valign="top" align="left" style="width: 321px; height: 14px;">
                <span class="normalTextSmallerBold">Employee Status<font color="red"> <b></b></font>
                </span>
            </td>
            <td valign="top" class="normalTextSmallerbold" style="height: 14px">
                <asp:DropDownList runat="server" ID="ddlstatus" AutoPostBack="true" DataTextField="statusname" DataValueField="statusid">
                    <asp:ListItem Text="ALL" Value="-1"></asp:ListItem>
                    <asp:ListItem Text="Active" Selected="True" Value="36"></asp:ListItem>
                    <asp:ListItem Text="Terminated" Value="38"></asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" style="height: 28px; width: 321px;">
                <span class="normalTextSmallerBold">Employee Name</span>&nbsp;&nbsp;&nbsp;
            </td>
            <td valign="middle" width="65%" style="height: 28px" bgcolor="#eeeeee">
                <div runat="server" id="Div4" style="border: 1px solid black; overflow: auto; position: static;
                    height: 140px; width: 778px; background-color: transparent;">
                    <asp:CheckBoxList ID="chkemployeename" runat="server" CssClass="normalTextSmaller"
                        RepeatDirection="Horizontal" RepeatColumns="4" DataValueField="employeeid" DataTextField="fname">
                    </asp:CheckBoxList>
                </div>
            </td>
            <td valign="top" width="13%" style="height: 28px" bgcolor="#eeeeee">
                <asp:CheckBox ID="ChkallEmp" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'chkemployeename');"></asp:CheckBox>
            </td>
        </tr>
        <tr id="rowfromdate" runat="server">
            <td valign="top" align="left" style="width: 321px; height: 14px;">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblfrmdt" runat="server" Text="From Date"></asp:Label><font color="red"><b>*</b>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" class="normalTextSmallerbold" style="height: 14px">
                <asp:TextBox runat="server" ID="txtfromdt" MaxLength="10" CssClass="fr4"> </asp:TextBox>
                [DD/MM/YYYY]&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtfromdt" ErrorMessage="Please Insert To Date "
                    ID="Requiredfieldvalidator1" ValidationGroup="test"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ValidationGroup="test"
                    ErrorMessage="Please enter proper From Date Ex. 01/02/2013" ControlToValidate="txtfromdt"
                    ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr id="rowtodateid" runat="server">
            <td valign="top" align="left" style="width: 321px" >
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lbltodt" runat="server" Text="To Date"></asp:Label><font color="red"><b>*</b>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" class="normalTextSmallerbold" colspan="2" bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txttodt" MaxLength="10" CssClass="fr4"> </asp:TextBox>
                [DD/MM/YYYY]&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txttodt" ErrorMessage="Please Insert To Date "
                    ID="Requiredfieldvalidator2" ValidationGroup="test"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ValidationGroup="test"
                    ErrorMessage="Please enter proper From Date Ex. 01/02/2013" ControlToValidate="txttodt"
                    ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr id="yrmonthrow" runat="server">
            <td valign="top" align="left" style="width: 321px">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="Label2" runat="server" Text="Date"></asp:Label><font color="red"><b>*</b>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" class="normalTextSmallerbold">
                <asp:Label ID="lblmonth" runat="server" Text="Month : "></asp:Label>
                <asp:DropDownList ID="ddlmonth" runat="server" Width="100px" AutoPostBack="true">
                </asp:DropDownList>
                <asp:Label ID="lblyear" runat="server" Text="Year : "></asp:Label>
                <asp:DropDownList ID="ddlYear" runat="server" Width="100px" AutoPostBack="true">
                </asp:DropDownList>
            </td>
        </tr>
        <tr id="amdelayrow" runat="server">
            <td valign="top" align="left" style="width: 321px">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblamdelay" runat="server" Text="AM Delay"></asp:Label>
                </span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            </td>
            <td valign="top" class="normalTextSmallerbold" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlAMCond" runat="server" CssClass="fr2" AutoPostBack="false"
                    onchange="HideTextBox(this,1);">
                    <asp:ListItem>All</asp:ListItem>
                    <asp:ListItem>=</asp:ListItem>
                    <asp:ListItem>&gt;</asp:ListItem>
                    <asp:ListItem>&lt;</asp:ListItem>
                    <asp:ListItem>&gt;=</asp:ListItem>
                    <asp:ListItem>&lt;=</asp:ListItem>
                </asp:DropDownList>
                &nbsp;<asp:TextBox runat="server" ID="txtamdelay" MaxLength="5" CssClass="fr4"> </asp:TextBox>
                In Minutes&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="Please enter only numbers"
                    ControlToValidate="txtamdelay" ValidationExpression="^([0-9]{0,5})$" ValidationGroup="test"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr id="pmdelayrow" runat="server">
            <td valign="top" align="left" style="width: 321px">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblpmdelay" runat="server" Text="PM Delay"></asp:Label>
                </span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            </td>
            <td valign="top" class="normalTextSmallerbold">
                <asp:DropDownList ID="ddlPMCond" runat="server" CssClass="fr2" AutoPostBack="false"
                    onchange="HideTextBox(this,2);">
                    <asp:ListItem>All</asp:ListItem>
                    <asp:ListItem>=</asp:ListItem>
                    <asp:ListItem>&gt;</asp:ListItem>
                    <asp:ListItem>&lt;</asp:ListItem>
                    <asp:ListItem>&gt;=</asp:ListItem>
                    <asp:ListItem>&lt;=</asp:ListItem>
                </asp:DropDownList>
                &nbsp;<asp:TextBox runat="server" ID="txtpmdelay" MaxLength="5" CssClass="fr4"> </asp:TextBox>
                In Minutes&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ErrorMessage="Please enter only numbers"
                    ControlToValidate="txtpmdelay" ValidationExpression="^([0-9]{0,5})$" ValidationGroup="test"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr id="dutyhoursrow" runat="server">
            <td valign="top" align="left" style="width: 321px">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lbldutyhours" runat="server" Text="Duty Hours"></asp:Label>
                </span>&nbsp;&nbsp;&nbsp;&nbsp;
            </td>
            <td valign="top" class="normalTextSmallerbold" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlDutycond" runat="server" CssClass="fr2" AutoPostBack="false"
                    onchange="HideTextBox(this,3);">
                    <asp:ListItem>All</asp:ListItem>
                    <asp:ListItem>=</asp:ListItem>
                    <asp:ListItem>&gt;</asp:ListItem>
                    <asp:ListItem>&lt;</asp:ListItem>
                    <asp:ListItem>&gt;=</asp:ListItem>
                    <asp:ListItem>&lt;=</asp:ListItem>
                </asp:DropDownList>
                &nbsp;<asp:TextBox runat="server" ID="txtdutyhours" MaxLength="5" CssClass="fr4"> </asp:TextBox>
                In Minutes&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ErrorMessage="Please enter only numbers"
                    ControlToValidate="txtdutyhours" ValidationExpression="^([0-9]{0,5})$" ValidationGroup="test"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr id="otrow" runat="server">
            <td valign="top" align="left" style="width: 321px">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblot" runat="server" Text="OT"></asp:Label>
                </span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            </td>
            <td valign="top" class="normalTextSmallerbold">
                <asp:DropDownList ID="ddlOTCond" runat="server" CssClass="fr2" AutoPostBack="false"
                    onchange="HideTextBox(this,4);">
                    <asp:ListItem>All</asp:ListItem>
                    <asp:ListItem>=</asp:ListItem>
                    <asp:ListItem>&gt;</asp:ListItem>
                    <asp:ListItem>&lt;</asp:ListItem>
                    <asp:ListItem>&gt;=</asp:ListItem>
                    <asp:ListItem>&lt;=</asp:ListItem>
                </asp:DropDownList>
                &nbsp;<asp:TextBox runat="server" ID="txtot" MaxLength="5" CssClass="fr4"> </asp:TextBox>
                In Minutes&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ErrorMessage="Please enter only numbers"
                    ControlToValidate="txtot" ValidationExpression="^([0-9]{0,5})$" ValidationGroup="test"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr id="reportyyrow" runat="server">
            <td valign="top" align="left" style="width: 321px; height: 14px;">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="Label1" runat="server" Text="Report Type"></asp:Label><font color="red"><b>*</b>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" class="normalTextSmallerbold" style="height: 14px" bgcolor="#eeeeee">
                <asp:RadioButton ID="rdbbyroute" runat="server" Text="By Route" GroupName="Report Type">
                </asp:RadioButton>
                <asp:RadioButton ID="rdbByemployee" runat="server" Text="By Employee" GroupName="Report Type">
                </asp:RadioButton>
            </td>
        </tr>
    </table>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td colspan="3">
            </td>
        </tr>
        <tr>
            <td colspan="3">
                <p>
                    &nbsp;</p>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="4">
                <table cellspacing="2" cellpadding="2" width="100%" border="0">
                    <tr align="left">
                        <td width="20%">
                        </td>
                        <td width="10%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
                        </td>
                        <td width="73%" align="left">
                            <input id="btnclose" accesskey="c" type="button" onclick="cancelme('../Default.aspx');"
                                value="Cancel" runat="server" name="btnclose">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <table>
        <tr>
            <td>
                &nbsp;
            </td>
            <td class="normalTextSmaller" style="width: 567px">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
                <asp:Label ID="lbldisplay" runat="server" Visible="false" ForeColor="red"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
            <td style="width: 567px" valign="top" colspan="3">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
            <td align="center" width="100%" colspan="4">
                <!--#Include virtual="../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
