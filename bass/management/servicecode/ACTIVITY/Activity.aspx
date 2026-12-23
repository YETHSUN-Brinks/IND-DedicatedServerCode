<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.Activity"  MasterPageFile ="~/MPBASSMain.master" CodeFile="Activity.aspx.vb" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>

<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Services<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Service Types<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Activity</font></asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">

	<table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>												
							
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
										   <td class="smlheading" valign="top" width="20%" align=left  >Activity</td>
										   <td class="smlheading" valign="top" width="20%" align=left  >Activity Code</td>
										     <td class="smlheading" valign="top" width="20%" align=left  >Remarks</td>									   
										   									
																					
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>							
											<td valign="top">
												<asp:TextBox ID="txtActivityName" Runat="server"  CssClass="fr2"></asp:TextBox>
											</td>
											<td valign="top">
											<%--<asp:dropdownlist id="ddllob"  Visible = "false "Runat="server" DataTextField="lob" DataValueField="lobid"
											CssClass="fr2"></asp:dropdownlist>--%>
												<asp:TextBox ID="txtActivityCode" Runat="server"  CssClass="fr2"></asp:TextBox>
											</td>
											<td valign="top">
												<asp:TextBox ID="txtremarks" Runat="server"  CssClass="fr2"></asp:TextBox>
											</td>								
											<td>
												<asp:ImageButton Runat=server ID="ibsearch" ImageUrl="../../../images/search1.gif" AlternateText="Search" AccessKey="s"></asp:ImageButton>
											</td>
										</tr>
									</table>
								</td>
							
							<tr>
								<td height="1" colspan="2" valign="top" bgcolor="#ffffff"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
							</tr>
							<tr>
								<td height="1" colspan="2" bgcolor="#000000" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
							</tr>
							<tr>
								<td align=left  height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
								
									<asp:DataGrid ID="dgservicegroup" Runat="server" Width="100%"  DataKeyField="activityid"
									 HeaderStyle-BackColor="#eeeeee" EnableViewState="True"   ShowFooter="true" AutoGenerateColumns="False" 
									 BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" 
									 AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" HorizontalAlign ="Left" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										
										<columns>
										
											<asp:templatecolumn >
												<headerstyle horizontalalign="left" width="7%" cssclass="grid-header"   verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" HorizontalAlign="Left" width="7%" ></itemstyle>
												<HeaderTemplate >												
												 <asp:HyperLink ID="hladd"   AccessKey="A" Runat=server NavigateUrl='EditActivity.aspx?flg=1' ImageUrl="../../../images/new.gif" Visible=<%#Session("IsAddAllowed")%> ></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="hdnlblActivityId"  Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.activityid")%>'></asp:Label>
													<%--<asp:HyperLink ID="hledit" AccessKey="E" Runat=server Visible=<%#Session("IsEditAllowed")%> imageurl="../../../images/icon-pencil.gif" ></asp:HyperLink>--%>
													<asp:HyperLink ID ="HlEdit" AccessKey="E" runat="server" Visible=<%#Session("IsEditAllowed")%> 
													imageurl="../../../images/icon-pencil.gif" ></asp:HyperLink>													
													<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
													<asp:imagebutton Runat="server" EnableViewState=False ImageUrl="../../../images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete"  CommandName="Delete" CausesValidation="False" ID="cmddel"></asp:imagebutton>
												</itemtemplate>
											</asp:templatecolumn>																																							
																
											<asp:templatecolumn Visible ="false">
												<headerstyle horizontalalign="left" width="10%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="10%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton  ID="lbActivityId"  Runat=server text='Activity Id' CommandArgument="ibcallGroup" CommandName="activityname"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibctivityId" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibcallGroup" CausesValidation=False CommandName="servicegroup" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Lblactivityid" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.activityid")%>' Visible=True />
												</itemtemplate>
											</asp:templatecolumn>					
											
											<asp:templatecolumn >
												<headerstyle horizontalalign="left" width="31%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="31%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<%--<asp:LinkButton  ID="activityname"  Runat=server text='Activity Name' CommandArgument="ibcallGroup" CommandName="activityname"  OnClick="sortme" ></asp:LinkButton>--%>
													<asp:Label ID="LblHdActivityName"  runat=server text= "Activity Name" Visible=True />
													<asp:ImageButton ID="ibctivityName" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibcallGroup" CausesValidation=False CommandName="servicegroup" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label3" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.activityname")%>' Visible=True />
												</itemtemplate>
											</asp:templatecolumn>
																												
											<asp:templatecolumn>
												<headerstyle horizontalalign="left" width="31%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="31%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
												<asp:Label ID="LblHdActivityCode"  runat=server text= "Activity Code" Visible=True />
													<%--<asp:LinkButton  ID="LblActivityCode" Runat=server text='Activity Code' CommandArgument="iblob" CommandName="lob"  OnClick="sortme" ></asp:LinkButton>--%>
													<asp:ImageButton ID="ibActivityCode" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="iblob" CausesValidation=False CommandName="activitycode" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label1" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.activitycode")%>' Visible=True />
												</itemtemplate>
											</asp:templatecolumn>
												
											<asp:templatecolumn>
												<headerstyle horizontalalign="left" width="31%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="31%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<%--<asp:LinkButton ID="lbremarks" Runat=server text='Remarks' CommandArgument="ibremarks" CommandName="remarks"  OnClick="sortme" ></asp:LinkButton>--%>
													<asp:Label ID="LblHdActivityRemark"  runat=server text= "Activity Remark" Visible=True />
													<asp:ImageButton ID="ibremarks" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibremarks" CausesValidation=False CommandName="remarks" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label4" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.remarks")%>' Visible=True />
												</itemtemplate>
											</asp:templatecolumn>
									
									</Columns>
									</asp:DataGrid>
									
								</td>
							</tr>
							
							<tr><td valign=top colspan=2 width="100%">
							<BA:PagePosition id="PagePosition" visible=True runat=server /></td></tr>
							<tr>
								<td colspan="2"><asp:ValidationSummary ID="vsmessage" Runat="server" CssClass ="normalTextSmaller" DisplayMode="List" EnableClientScript="True" HeaderText="We have found following Errors." ShowSummary="True"></asp:ValidationSummary></td>
							</tr>							
						<tr>
									<td  vAlign="top" colSpan="2" align="center"><!--#Include virtual="../../../includes/hotkeylist.inc"--></td>
							</tr>

						</table>
					</asp:Content>