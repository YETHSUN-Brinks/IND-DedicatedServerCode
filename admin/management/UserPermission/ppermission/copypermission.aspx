<%@ Page Language="vb" AutoEventWireup="false" Inherits="Admin.CopyPermission"  MasterPageFile ="~/MPAdminMain.master" CodeFile="copypermission.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>

<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="/../../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;User 
											&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;
												Copy Permission</font></font></font></asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">
		<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2" style="HEIGHT: 10px"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>																
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">From Group<font color="red"><b>*</b></font></span></td>
								<td valign="top" >
									<asp:DropDownList ID="ddlsourcegroup" AutoPostBack="false" runat="server" DataTextField="groupname" DataValueField="groupid"></asp:DropDownList>
									<asp:RequiredFieldValidator ID="rfvSource" CssClass="normalTextSmallerBold" ControlToValidate="ddlsourcegroup" runat="server" Display="Static" ErrorMessage="Please Select From Group Name"></asp:RequiredFieldValidator>
								</td>								
    							</tr>	
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">To Group<font color="red"><b>*</b></font></span></td>
								<td valign="top" bgcolor="#eeeeee">
									<asp:DropDownList ID="ddltargetgroup" AutoPostBack="false" runat="server" DataTextField="groupname" DataValueField="groupid"></asp:DropDownList>
									<asp:RequiredFieldValidator ID="rfvTarget" CssClass="normalTextSmallerBold" ControlToValidate="ddltargetgroup" runat="server" Display="Static" ErrorMessage="Please Select To Group Name"></asp:RequiredFieldValidator>
								</td>								
							</tr>	
							<tr>
								<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" EnableClientScript="True"
										DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"></asp:validationsummary></td>
							</tr>							
							<tr>
								<td width="100%" colSpan="2">
									<table cellSpacing="2" cellPadding="3" width="100%" border="0">
										<tr>
											<td width="28%">&nbsp;</td>
											<td vAlign="top" align="right" width="10%"><input id="lbsubmit" type="submit" value="Copy Permission" name="lbsubmit" runat="server">
											</td>
											<td vAlign="top" align="left" width="10%"><input onclick="cancelme('../../../default.aspx')" type="button" value="Cancel">
											</td>
											<td>&nbsp;</td>
										</tr>
									</table>
								</td>
							</tr>
							<tr>
								<td class="normalTextSmaller" align="center" colSpan="2"><asp:label id="lblmessage" Runat="server" EnableViewState="False"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" colSpan="2" height="215"><span class="normalTextSmaller"><font color="red"><b>*</b></font>
										are required fields</span>&nbsp;</td>
							</tr>
						</table>
					</asp:Content>
