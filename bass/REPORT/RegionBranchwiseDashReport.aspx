<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="RegionBranchwiseDashReport.aspx.vb" Inherits="REPORT_RegionBranchwiseDashReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    &nbsp;&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        title="Home" href="../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Report&nbsp;</font>
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Indent
    </font>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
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
       

    </script>
    <script type="text/javascript">


        function convert(str) {
            var date = new Date(str),
                mnth = ("0" + (date.getMonth() + 1)).slice(-2),
                day = ("0" + date.getDate()).slice(-2);
            return [day, mnth, date.getFullYear()].join("/");
        }
        function dateSelectionChanged(sender, args) {
            selectedDate = sender.get_selectedDate();
            sender.set_selectedDate(selectedDate);
            convert(selectedDate)
            __doPostBack('TextBoxReplenishment', convert(selectedDate));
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
            <td valign="top" align="left" width="25%">
                <span class="normaltextsmallerbold">Type <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" align="left" width="63%">
             <asp:RadioButton ID="rdbtnboth" runat="server" Text="All" CssClass="normalTextSmallerbold"
                    GroupName="conso" AutoPostBack="true" Checked="true" />
                &nbsp;&nbsp;&nbsp;&nbsp;
                <asp:RadioButton ID="rdbtnconsolidated" runat="server" Text="Regionwise" CssClass="normalTextSmallerbold"
                    GroupName="conso" AutoPostBack="true"/>
                &nbsp;&nbsp;&nbsp;&nbsp;
                <asp:RadioButton ID="rdbtnfeederbranchwise" runat="server" Text="Branchwise" CssClass="normalTextSmallerbold"
                    GroupName="conso" AutoPostBack="true" />
            </td>
        </tr>
        <tr runat="server" id="hdregion">
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Region<font color="red"><b>*</b></font></span>
            </td>
            <td width="65%" bgcolor="#eeeeee">
                <div runat="server" id="Div2" style="overflow: auto; position: static; height: 100px;
                    border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                    width: 600px; border-bottom: black 1px solid; background-color: transparent;">
                    <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkRegion"
                        AutoPostBack="True" RepeatDirection="Horizontal" DataValueField="zoneid" DataTextField="zonename"
                        RepeatColumns="3">
                    </asp:CheckBoxList>
                </div>
            </td>
            <td valign="top" width="13%" bgcolor="#eeeeee">
                <asp:CheckBox runat="server" AutoPostBack="true" CssClass="normalTextSmallerbold"
                    ID="chlallregion" onClick="javascript:SelectAll(this.checked,this.id,'chkRegion');"
                    Text="Select All" />
            </td>
        </tr>
        <tr runat="server" id="hdbranch">
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Branch<font color="red"><b>*</b></font></span>
            </td>
            <td width="65%" bgcolor="#eeeeee">
                <div runat="server" id="Div1" style="overflow: auto; position: static; height: 100px;
                    border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                    width: 600px; border-bottom: black 1px solid; background-color: transparent;">
                    <asp:CheckBoxList ID="ddlbranch" runat="server" CssClass="normalTextSmallerbold" RepeatDirection="Horizontal"
                        RepeatColumns="3" DataValueField="branchid" AutoPostBack="true" DataTextField="branchname">
                    </asp:CheckBoxList>
                </div>
            </td>
            <td valign="top" width="13%" bgcolor="#eeeeee">
                <asp:CheckBox ID="CheckBox1" AutoPostBack="true" runat="server" Text="Select All"
                    CssClass="normalTextSmallerBold" onclick="javascript:SelectAll(this.checked,this.id,'ddlbranch');">
                </asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">From Month<font color="red"><b>*</b></font></span>
            </td>
            <td width="65%">
                <span class="normalTextSmallerBold">Month<font color="red"><b>*</b></font></span>
                 &nbsp;&nbsp; &nbsp;&nbsp;
                <asp:DropDownList ID="ddlmonth1" runat="server" CssClass="fr2" DataTextField="monthname"
                    DataValueField="monthid">
                </asp:DropDownList>
                &nbsp;&nbsp;
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" CssClass="normalTextSmallerBold"
                    ControlToValidate="ddlmonth1" ErrorMessage="Please enter Month" Display="Dynamic"></asp:RequiredFieldValidator>
                 &nbsp;&nbsp; &nbsp;&nbsp; 
                <span class="normalTextSmallerBold">Year<font color="red"><b>*</b></font></span>
                 &nbsp;&nbsp; &nbsp;&nbsp; 
                <asp:DropDownList ID="ddlyear1" runat="server" CssClass="fr2" DataTextField="year"
                    DataValueField="yearid">
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator3" runat="server" CssClass="normalTextSmallerBold"
                    ControlToValidate="ddlyear1" ErrorMessage="Please enter Year" Display="Dynamic"></asp:RequiredFieldValidator>
            </td>
            <td valign="top" width="13%">
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">To Month</span>
            </td>
            <td width="65%" bgcolor="#eeeeee">
            <span class="normalTextSmallerBold">Month<font color="red"><b>*</b></font></span>
                 &nbsp;&nbsp; &nbsp;&nbsp;
               <asp:DropDownList ID="ddlmonth2" runat="server" CssClass="fr2" DataTextField="monthname"
                    DataValueField="monthid">
                </asp:DropDownList>
                &nbsp;&nbsp;
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator4" runat="server" CssClass="normalTextSmallerBold"
                    ControlToValidate="ddlmonth2" ErrorMessage="Please enter Month" Display="Dynamic"></asp:RequiredFieldValidator>
                 &nbsp;&nbsp; &nbsp;&nbsp; 
                 <span class="normalTextSmallerBold">Year<font color="red"><b>*</b></font></span>
                 &nbsp;&nbsp; &nbsp;&nbsp; 
                <asp:DropDownList ID="ddlyear2" runat="server" CssClass="fr2" DataTextField="year"
                    DataValueField="yearid">
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator2" runat="server" CssClass="normalTextSmallerBold"
                    ControlToValidate="ddlyear2" ErrorMessage="Please enter Year" Display="Dynamic"></asp:RequiredFieldValidator>
            </td>
            <td valign="top" width="13%" bgcolor="#eeeeee">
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
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False" ForeColor="Red"
                    Font-Bold="true"></asp:Label>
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
            </td>
        </tr>
    </table>
</asp:Content>
