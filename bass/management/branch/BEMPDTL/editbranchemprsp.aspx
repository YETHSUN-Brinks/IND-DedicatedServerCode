<%@ Reference Page="~/ErrMessage.aspx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editbranchemprsp" MasterPageFile="~/MPBASSMain.master" CodeFile="editbranchemprsp.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Employee Master<img alt="" hspace="0"
                    src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit RSP/NickName Allocation</font>
</asp:Content>

<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">
    <script language="javascript">
        function checkalllock() {
            var mh = document.getElementById("ctl00_CPH2_cbmhlock")
            var sg = document.getElementById("ctl00_CPH2_cbsnglock")
            var fixed = document.getElementById("ctl00_CPH2_cbfixedCheckbox2")
            var perto = document.getElementById("ctl00_CPH2_cbchkpertolock")


            if (mh.checked == false && sg.checked == false && fixed.checked == false && perto==false ) {
                alert("Please Select atleast one Lock");
                return false;
            }
            if (Page_ClientValidate() == true) { return true }
            else { return false }
        }

        function validatenumerics(key) {
           var keycode = (key.which) ? key.which : key.keyCode;
          

           if (keycode > 31 && (keycode < 48 || keycode > 57)) {
               alert(" Enter Only Number");
               return false;
           }
           else return true;


       }
    </script>
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%"><span class="normalTextSmallerBold">Branch<font color="red">
                <b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataValueField="branchid" AutoPostBack="true" DataTextField="branchname"></asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../branch/editbranch.aspx?flg=3&amp;su=')"><img alt="Add New Branch" src="../../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="Rngddlbranch" runat="server" ControlToValidate="ddlbranch" MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select branch " Type="integer" Display="Dynamic" CssClass="normalTextSmaller"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%"><span class="normalTextSmallerBold">Employee<font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlemp" runat="server" CssClass="fr2" DataTextField="fname" DataValueField="employeeid" AutoPostBack="true"></asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../bemp/editbranchemployees.aspx?flg=3&amp;su=')"><img src="../../../images/new.gif" border="0" alt="Add New Status"></a>
                <asp:RangeValidator ID="rvemp" ControlToValidate="ddlemp" CssClass="normaltextsmaller" Display="Dynamic" EnableClientScript="True" ErrorMessage="Please select the employee" MaximumValue="9999999" MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%"><span class="normalTextSmallerBold">Nick Name <font color="red">
                <b></b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtnick" runat="server" MaxLength="50" CssClass="fr2"></asp:TextBox></td>
            
        <tr>
            <td valign="top" align="left" width="25%"><span class="normalTextSmallerBold">MH Lock 
										Access <font color="red"><b></b></font></span>
            </td>
            <td align="left" valign="top" width="75%" bgcolor="#eeeeee">
                <asp:CheckBox ID="cbmhlock" CssClass="fr2" AutoPostBack="True" Checked="False" runat="server"></asp:CheckBox>
                &nbsp;<asp:TextBox ID="txtrsp1" runat="server" MaxLength="50" CssClass="fr2"></asp:TextBox>
               <%-- <asp:RequiredFieldValidator ID="rqvrsp1" runat="server" ControlToValidate="txtrsp1" ErrorMessage="Please Enter MH LOCK RSP1 For Employee"
                    Display="Dynamic" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>--%>
                &nbsp;
                <asp:CheckBox ID="cbmhtouchkey" CssClass="fr2" AutoPostBack="True" Checked="False" runat="server" Visible="false"></asp:CheckBox>
				<asp:Label Visible="False" ID="lbltkmh" CssClass="normalTextSmallerBold" runat="server">MH Touch key ID</asp:Label>
                &nbsp;&nbsp;<asp:TextBox ID="txttkidmh" runat="server" MaxLength="50" CssClass="fr2" Enabled="false"></asp:TextBox>
            </td>
            <tr>
                <td valign="top" align="left" width="25%"><span class="normalTextSmallerBold">SNG Lock 
										Access <font color="red"><b></b></font></span>
                </td>
                <td valign="top">
                    <asp:CheckBox ID="cbsnglock" CssClass="fr2" AutoPostBack="True" Checked="False" runat="server"></asp:CheckBox>
                    &nbsp;<asp:TextBox ID="txtsnglock" runat="server" MaxLength="50" CssClass="fr2"></asp:TextBox>
                    <%--<asp:RequiredFieldValidator ID="rfvsng" runat="server" CssClass="normaltextsmaller" ControlToValidate="txtsnglock" Display="Dynamic" EnableClientScript="True" ErrorMessage="Please Enter SNG LOCK Number"></asp:RequiredFieldValidator>--%>
                    &nbsp;<asp:CheckBox ID="cbsngtouchkey" CssClass="fr2" AutoPostBack="True" Checked="False" runat="server" Visible="false"></asp:CheckBox>
                    &nbsp;<asp:Label Visible="False" ID="lbltouchkey" CssClass="normalTextSmallerBold" runat="server">SNG Touch key ID</asp:Label>
                    &nbsp;<asp:TextBox ID="txttouchkey" runat="server" Visible="False" MaxLength="50" CssClass="fr2" Enabled="false"></asp:TextBox>                    
                    &nbsp;<asp:CheckBox ID="cbsngemppin" CssClass="fr2" AutoPostBack="True" Checked="False" runat="server" Visible="false"></asp:CheckBox>
                     &nbsp;<asp:Label Visible="False" ID="lblsngemployeepin" CssClass="normalTextSmallerBold" runat="server">Employee Pin</asp:Label>
                    &nbsp;<asp:TextBox ID="txtsngemployeepin" runat="server" Visible="False" MaxLength="20" CssClass="fr2" Enabled="false"  onkeypress="return validatenumerics(event);"  xmlns:asp="#unknown"></asp:TextBox>                    
                    <%--<asp:RequiredFieldValidator ID="rfvtouchkey" runat="server" CssClass="normaltextsmaller" ControlToValidate="txttouchkey" Display="Dynamic" EnableClientScript="True" ErrorMessage="Please Enter touch key"></asp:RequiredFieldValidator>--%>
                </td>
                <tr>
                     <td valign="top" align="left" width="25%"><span class="normalTextSmallerBold">PERTO Lock 
										Access <font color="red"><b></b></font></span>
                </td>
                <td valign="top">
                    <asp:CheckBox ID="chkpertolock" CssClass="fr2" AutoPostBack="True" Checked="False" runat="server"></asp:CheckBox>
                    &nbsp;<asp:TextBox ID="txtpertolock" runat="server" MaxLength="50" CssClass="fr2"></asp:TextBox>
                    &nbsp;<asp:CheckBox ID="cbpertochkey" CssClass="fr2" AutoPostBack="True" Checked="False" runat="server" Visible="false"></asp:CheckBox>
                    &nbsp;<asp:Label Visible="False" ID="lbltouchkeyperto" CssClass="normalTextSmallerBold" runat="server">PERTO Touch key ID</asp:Label>
                    &nbsp;<asp:TextBox ID="txtpertotouchkey" runat="server" Visible="False" MaxLength="50" CssClass="fr2" Enabled="false"></asp:TextBox>  
                    
                    &nbsp;<asp:CheckBox ID="cbempin" CssClass="fr2" AutoPostBack="True" Checked="False" runat="server" Visible="false"></asp:CheckBox>
                     &nbsp;<asp:Label Visible="False" ID="lblemployeepin" CssClass="normalTextSmallerBold" runat="server" >Employee Pin</asp:Label>
                    &nbsp;<asp:TextBox ID="txtpertoempyeepin" runat="server" Visible="False" MaxLength="20" CssClass="fr2" Enabled="false" onkeypress="return validatenumerics(event);"  xmlns:asp="#unknown"></asp:TextBox>                    
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%"><span class="normalTextSmallerBold">Manual/fixed 
										Access <font color="red"><b></b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:CheckBox ID="cbfixedCheckbox2" AutoPostBack="True" CssClass="fr2" Checked="False" runat="server"></asp:CheckBox>&nbsp;
									<asp:TextBox ID="txtmanuallock" runat="server" MaxLength="50" CssClass="fr2"></asp:TextBox>
                        <%--<asp:RequiredFieldValidator ID="rfvmanual" ControlToValidate="txtmanuallock" CssClass="normaltextsmaller" Display="Dynamic" EnableClientScript="True" ErrorMessage="Please enetr the manual lock number" runat="server"></asp:RequiredFieldValidator>--%>
                    </td>
                </tr>
        <tr>
            <td valign="top" align="left" width="25%"><span class="normalTextSmallerBold">IsBackup
										 <font color="red"><b></b></font></span>
            </td>
            <td valign="top">
                <asp:CheckBox ID="cbisbackup" AutoPostBack="false" CssClass="fr2" Checked="False" runat="server"></asp:CheckBox>&nbsp;
            </td>
        </tr>

        <tr>
            <td valign="top" align="left" width="25%"><span class="normalTextSmallerBold">Question <font color="red">
                <b></b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtquestion" runat="server" MaxLength="50" CssClass="fr2"></asp:TextBox></td>
            <tr>
            <td valign="top" align="left" width="25%"><span class="normalTextSmallerBold">Answer<font color="red">
                <b></b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtanswer" runat="server" MaxLength="50" CssClass="fr2"></asp:TextBox></td>
            <tr>
            <td valign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
            <td valign="top">
                <asp:TextBox ID="txtremarks" runat="server" MaxLength="250" CssClass="fr2" TextMode="MultiLine"
                    Rows='4' Width='320'></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%"><span class="normalTextSmallerbold">
                <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedby" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%"><span class="normalTextSmallerbold">
                <asp:Label ID="lblmodifiedon" runat="server">Modified On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top">
                <asp:TextBox ID="txtmodifiedon" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller" DisplayMode="BulletList"
                    HeaderText="We have found following Errors" ShowSummary="True" EnableClientScript="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2"><font color="red">
                <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Visible="False"
                    Text="Please select Vendor Name"></asp:Label></font></td>
        </tr>
        <tr>
            <td colspan="2"><font color="red">
                <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Visible="False"
                    Text="Please select Product Name"></asp:Label></font></td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%"></td>
                        <td valign="top" align="left" width="8%">
                            <input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server" accesskey="s"></td>
                        <td valign="top" align="left" width="15%">
                            <input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server" accesskey="e"></td>
                        <td valign="top" align="left" width="10%">
                            <input id="btnclose" type="button" value="Cancel" accesskey="c" name="btnclose" runat="server">
                        <td width="42%"></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" colspan="2"><span class="normalTextSmaller"><font color="red"><b>*</b></font>
                are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="center">
                <!--#Include virtual="../../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
