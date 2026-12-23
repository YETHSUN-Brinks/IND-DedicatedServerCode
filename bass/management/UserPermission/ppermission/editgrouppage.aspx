<%@ Reference Control="~/usercontrols/accesstype.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editgrouppage" MasterPageFile ="~/MPBASSMain.master" CodeFile="editgrouppage.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="/../../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;User 
											&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;
												Page Group </font></font></font></asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">



		<script language="javascript">
			function getListSelectedValues()
			{
				var Source = document.getElementById("ddlGroup")
				var Target = document.getElementById("hdnGroup")
				var val = Source.value
				Target.value = val;
				
				/*if (val != null && val != '' && val!='null')
					{return true;}
				else {return false;	}*/
			}
			
			
		</script>
				<table class="tan-border" cellSpacing="2" cellPadding="2" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmaller">Group Name<font color="red"><b>*</b></font></span></td>
								<td vAlign="top" width="75%">
									<table cellspacing="0" cellpadding="0" border="0" width="100%">
										<tr>
											<td>
												<asp:DropDownList ID="ddlGroup" Runat="server" DataValueField="GroupId" DataTextField="GroupName" AutoPostBack="false"></asp:DropDownList>												
												<asp:Label ID="hdnlblGroupId" Visible=False Runat=server></asp:Label>
											</td>
											<td><asp:ImageButton Runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif" AlternateText="Search"></asp:ImageButton></td>
										</tr>
									</table>
								</td>
							</tr>
							<tr>
								<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" EnableClientScript="True" DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"></asp:validationsummary></td>
							</tr>
							<tr>
								<td colspan="2">
									<asp:Label ID="lblmsg"  ForeColor=#ff3333 Runat=server></asp:Label>
								</td>
							</tr>
							<tr>
								<td vAlign="top" bgColor="#ffffff" colSpan="2" height="300">
									<asp:datagrid id="dgPage" Runat="server" Width="100%" AllowPaging="True" BorderColor="#ffffff" BorderWidth="0 px" AllowSorting="True" Font-Names="verdana" CellSpacing="0" CellPadding="2" BorderStyle="None" DataKeyField="pageid" AutoGenerateColumns="False" ShowFooter="true" EnableViewState="True" HeaderStyle-BackColor="#eeeeee">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="80px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="60px" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbPageId" Runat="server" CommandArgument="ibPageId" text='Page Id' CommandName="pageid" OnClick="SortMe"></asp:LinkButton>
													<asp:ImageButton ID="ibPageId" Runat="server" Visible="False" CommandArgument="ibPageId" AlternateText="Sort" ImageUrl="../../../images/up.gif" CausesValidation="False" CommandName="pageid" OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblpageid" CssClass="normalTextSmaller" Text='&nbsp;<%#DataBinder.Eval(Container, "DataItem.pageid")%>' Runat="server" />
												</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="150px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="250px" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbPage" Runat="server" CommandArgument="ibpage" text='Page Description' CommandName="pagedesc" OnClick="SortMe"></asp:LinkButton>
													<asp:ImageButton ID="ibpage" Runat="server" Visible="False" CommandArgument="ibpage" AlternateText="Sort" ImageUrl="../../../images/up.gif" CausesValidation="False" CommandName="Description" OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblname" CssClass="normalTextSmaller" Text='&nbsp;<%#DataBinder.Eval(Container, "DataItem.pagedesc")%>' Runat="server" />
												</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle width="100px" cssclass="grid-item"></itemstyle>
												<HeaderTemplate>
													<asp:Label ID="lblaccess" Runat="server" CssClass="normalTextSmaller">Access</asp:Label>
												</HeaderTemplate>
												<itemtemplate>
													<BA:AccessType id="ucAccessType" runat="server" CheckAccess="0" />
												</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="115px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle width="173px" cssclass="grid-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbUpdate" Runat="server" text='Update'></asp:LinkButton>
													<asp:ImageButton ID="ibUpdate" Runat="server" Visible="False" AlternateText="Sort" ImageUrl="../../../images/up.gif" CausesValidation="False"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Button ID="btnUpdate" Visible=<%#Session("IsEditAllowed")%> CssClass="normalTextSmaller" Text='&nbsp;Update' Runat="server" CommandName="Update"></asp:Button>
												</itemtemplate>
											</asp:templatecolumn>
										</columns>
									</asp:datagrid>
								</td>
							</tr>
							<tr>
								<td width="100%" colSpan="2">
									<table cellSpacing="2" cellPadding="3" width="100%" border="0">
										<tr>
											<td width="40%">&nbsp;</td>
											<td vAlign="top" align="left" width="10%"><input onclick="cancelme('GroupPage.aspx')" type="button" value="Cancel">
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