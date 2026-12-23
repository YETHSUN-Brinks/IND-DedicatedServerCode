<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editusermas" MasterPageFile ="~/MPBASSMain.master" CodeFile="editusermas.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="/../../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;User 
											
											</font></font></asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">

<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2" style="HEIGHT: 10px"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td valign="top" align="left" width="25%"><span class="normalTextsmallerBold">Branch<font color="red"><b>*</b></font></span></td>   
								<td valign="top"><asp:DropDownList ID="ddlbranch"  AutoPostBack=True Runat="server" CssClass="fr2" DataTextField="branchname" DataValueField="branchid"></asp:DropDownList>&nbsp;&nbsp;<asp:RangeValidator ID="rvbranch" Runat ="server" CssClass="normalTextSmallerBold" MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlbranch" ErrorMessage="Please Select Branch" Type=Integer></asp:RangeValidator></td> 
							</tr>
							<tr>
								<td valign="top" align="left" width="25%"><span class="normalTextsmallerBold">Employee Name<font color="red"><b>*</b></font></span></td>   
								<td valign="top"><asp:DropDownList ID="ddlemp" Runat="server" CssClass="fr2" DataTextField="fname" DataValueField="employeeid"></asp:DropDownList>&nbsp;&nbsp;
								<A href="javascript:GetUrl('../../../management/branch/bemp/editbranchemployees.aspx?flg=3&amp;su=')">
							<IMG alt="Add New Employee" src="../../../images/new.gif" border="0"></A>
								<asp:RangeValidator ID="Rangevalidator1" Runat ="server" CssClass="normalTextSmallerBold" MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlemp" ErrorMessage="Please Select Employee" Type=Integer></asp:RangeValidator></td> 
							</tr>
							
							<tr>
								<td valign="top" align="left" width="25%"><span class="normalTextSmallerBold">Group<font color="red"><b>*</b></font></span></td>    
								<td valign="top" bgcolor="#eeeeee" ><asp:DropDownList ID="ddlgroup" Runat="server" CssClass="fr2" DataTextField="groupname" DataValueField="groupid"></asp:DropDownList>&nbsp;&nbsp;
								<A href="javascript:GetUrl('../../../management/UserPermission/group/editGroup.aspx?flg=3&amp;su=')">
							<IMG alt="Add New Group" src="../../../images/new.gif" border="0"></A>
								<asp:RangeValidator ID="rvgroup" Runat ="server" CssClass="normalTextSmallerBold" MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlgroup" ErrorMessage="Please Select Group" Type=Integer></asp:RangeValidator></td>  
							</tr>
							
														
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Login Name<font color="red"><b>*</b></font></span></td>
								<td valign="top">									
									
									<asp:TextBox ID="txtuser" Runat="server" CssClass="fr2"></asp:TextBox><asp:RequiredFieldValidator ID="Requiredfieldvalidator1" Runat="server" EnableClientScript="True" Display="Dynamic" CssClass="normalTextSmallerBold"  ErrorMessage="Please enter the user name" ControlToValidate="txtuser"></asp:RequiredFieldValidator>
								</td>
							</tr>							
							
							
							<tr>
								
								    <td valign="top" align="left" width="25%"><span class="normalTextSmallerBold"><asp:label ID="lblpwd" text="Password" Runat="server"></asp:label><font color="red"><b>*</b></font></span></td> 
								    
								<td valign="top" bgcolor="#eeeeee"><asp:TextBox ID="txtpwd" Runat="server" CssClass="fr2" visible=True TextMode="Password"></asp:TextBox><asp:RequiredFieldValidator ID="rfvpwd" Runat="server" EnableClientScript="True" Display="Dynamic" CssClass="normalTextSmallerBold"  ErrorMessage="Please enter the password" ControlToValidate="txtpwd"></asp:RequiredFieldValidator></td> 								
							</tr>																						
							<tr>
								<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" EnableClientScript="True"
										DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"></asp:validationsummary></td>
							</tr>
							<tr>
								<td colSpan="2"><font color="red"><asp:Label id="lblErrMsgVendor" Visible="False" CssClass="normalTextSmaller" runat="server"
											text="Please select Vendor Name"></asp:Label></font></td>
							</tr>							
							<tr>
								<td colSpan="2"><font color="red"><asp:Label id="lblErrMsgProduct" Visible="False" CssClass="normalTextSmaller" runat="server"
											text="Please select Product Name"></asp:Label></font></td>
							</tr>
							<tr>
								<td width="100%" colSpan="2">
									<table cellSpacing="2" cellPadding="3" width="100%" border="0">
										<tr>
											<td width="22%">&nbsp;</td>
											<td vAlign="top" align="right" width="10%"><input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server">
											</td>
											<td vAlign="top" align="left" width="10%"><input id="btnclose" runat=server  accessKey="c" type="button" value="Cancel">
											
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