
<%@ Page Language="vb" AutoEventWireup="false" Inherits="Admin.userbranch"  MasterPageFile ="~/MPAdminMain.master" CodeFile="userbranch.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<script type="text/javascript" >
    function SelectAll(chkVal, idVal, conName) {
        var conlength = conName.length;
        var frm = document.forms[0];

        if (idVal.indexOf('conName') != -1 && chkVal == true)
            alert(5)
        for (i = 0; i < frm.length; i++) {
            if (idVal.indexOf(idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {
                if (chkVal == true) {
                    frm.elements[i].checked = true;
                }
                else {
                    frm.elements[i].checked = false;
                }
            }
        }
    }
</script>

&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"/><font face="arial" size="1">&nbsp;<A title="Home" href="/../../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;User 
											&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;User 
												Branch </font></font></font>
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">

		<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="3" style="HEIGHT: 10px"><asp:label id="lbltitle" Runat="server" ></asp:label></td>
							</tr>
							<tr>
							    <td valign="top" align="left" width="20%"><span class="normalTextSmallerBold">Agency<font color="red"><b>*</b></font></span></td>
							    <td valign="top" width="70%">
							        <asp:DropDownList ID="ddlAgency" runat="server" CssClass="fr2" DataValueField="agencyid" DataTextField="agencyname" AutoPostBack="true"></asp:DropDownList>
							        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="ddlAgency" ErrorMessage="Please Select Agency Name" Display="Dynamic"></asp:RequiredFieldValidator>
							        <asp:RangeValidator ID="RangeValidator10" Runat ="server" CssClass="normalTextSmallerBold" MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlAgency" ErrorMessage="Please Select Agency" Type=Integer></asp:RangeValidator>       	
							    </td>
							    <td width="10%">
							    </td>
							</tr>							
							<tr>
								<td vAlign="top" align="left" width="20%"><span class="normalTextSmallerBold">User<font color="red"><b>*</b></font></span></td>
								<td valign="top" width="70%">
									<asp:DropDownList ID="ddluser" Runat="server" CssClass="fr2" DataValueField="userid" DataTextField="username" AutoPostBack="True"></asp:DropDownList>&nbsp;&nbsp;<a href="javascript:GetUrl('../../UserPermission/user/editusermas.aspx?flg=3&amp;su=')"><img src="../../../images/new.gif" alt="Add New User" border="0"></a>
									<asp:RequiredFieldValidator ID="rfvuser" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="ddluser" ErrorMessage="Please Select User Name" Display="Dynamic"></asp:RequiredFieldValidator>
									<asp:RangeValidator ID="rvuser" Runat ="server" CssClass="normalTextSmallerBold" MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddluser" ErrorMessage="Please Select User" Type=Integer></asp:RangeValidator>       	
								</td>
								<td width="10%" ></td>
							</tr>
							<tr>
								<td valign="top" align="left" width="20%"><span class="normalTextSmallerBold">Branch</span></td>     
								<td valign="top" bgcolor="#eeeeee" width="70%">
								<asp:CheckBoxList ID="cblcheck" CssClass="normalTextSmaller" Runat="server" RepeatColumns="6" RepeatLayout="Table" RepeatDirection="Horizontal" DataTextField="branchname" DataValueField="branchid"></asp:CheckBoxList></td> 
								<td valign="top" >
                                        <asp:CheckBox ID="chkbranchall" onclick="javascript:return SelectAll(this.checked,this.id,'cblcheck');"
                                            runat="server" CssClass="normalTextSmallerBold" Text="Select All"></asp:CheckBox>
								</td>
								
							</tr>																					
							<tr>
								<td colSpan="3"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" EnableClientScript="True"
										DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"></asp:validationsummary></td>
							</tr>
							<tr>
								<td colSpan="3"><font color="red"><asp:Label id="lblErrMsgVendor" Visible="False" CssClass="normalTextSmaller" runat="server"
											text="Please select Vendor Name"></asp:Label></font></td>
							</tr>
							<tr>
								<td colSpan="3"><font color="red"><asp:Label id="lblErrMsgProduct" Visible="False" CssClass="normalTextSmaller" runat="server"
											text="Please select Product Name"></asp:Label></font></td>
							</tr>
							<tr>
								<td width="100%" colSpan="3">
									<table cellSpacing="2" cellPadding="3" width="100%" border="0">
										<tr>
											<td width="25%">&nbsp;</td>
											<td vAlign="top" align="left" width="6%"><input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server">
											</td>
											<td vAlign="top" align="left" width="10%"><input id="btnclose" runat="server" accesskey="c" type="button" value="Cancel">
											</td>
											<td>&nbsp;</td>
										</tr>
									</table>
								</td>
							</tr>
							<tr>
								<td class="normalTextSmaller" align="center" colSpan="3"><asp:label id="lblmessage" Runat="server" EnableViewState="False"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" colSpan="3" height="215"><span class="normalTextSmaller"><font color="red"><b>*</b></font>
										are required fields</span>&nbsp;</td>
							</tr>
						</table>
		</asp:Content>		