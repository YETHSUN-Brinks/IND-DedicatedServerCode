<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="agencydetails.aspx.vb" Inherits="BASS.agencydetails" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"/><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"/><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Agency<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Agency Details</font>								
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
<table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
											<td class="smlheading" valign="top" width="25%">Agency Name</td>
											<td class="smlheading" valign="top" width="20%">Agency Code</td>
											<td class="smlheading" valign="top" width="18%">Agency Type</td>
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											<td valign="top">
												<asp:TextBox ID="txtagencyname" CssClass="fr2" MaxLength="20"  Width =250px 
                                                    Runat="server"></asp:TextBox> 
											</td>
											<td valign="top">
												<asp:TextBox ID="txtcode" CssClass="fr2" MaxLength="20" Width =200px  
                                                    Runat="server"></asp:TextBox> 
											</td>  
											<td valign="top">
												<asp:DropDownList ID="ddlAgencyType" Runat="server"   CssClass="fr2" 
                                                    DataTextField="agencyname" DataValueField="agencyid" AutoPostBack="true" 
                                                    Width="150px">
                                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                    <asp:ListItem Value="1">InHouse</asp:ListItem>
                                                    <asp:ListItem Value="2">OutSource</asp:ListItem>
                                                </asp:DropDownList>
											</td>
											<td>
												<asp:ImageButton Runat="server" ID="ibsearch" ImageUrl="../../images/search1.gif" AlternateText="Search" AccessKey ="s"></asp:ImageButton>
											</td>
										</tr>
									</table>
								</td>
							</tr>
							
							<tr>
								<td height="1" colspan="2" valign="top" bgcolor="#ffffff"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
							</tr>
							<tr>
								<td height="1" colspan="2" bgcolor="#000000" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
							</tr>
							
							<tr>
								<td height="300" valign="top" colspan="2" bgcolor="#ffffff" width="100%">
								
									<asp:DataGrid ID="dgagency" Runat="server" Width="100%" DataKeyField="agencyid" HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2"
										CellSpacing="0" Font-Names="verdana"  BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header" Width="80px"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>																															
											<asp:templatecolumn>											
												<headerstyle horizontalalign="center" width="3%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column"  VerticalAlign=Top  width="3%" ></itemstyle>
												<HeaderTemplate>
													<asp:HyperLink ID="hladd" Runat="server" NavigateUrl='editagencymas.aspx?flg=1' ImageUrl="../../images/new.gif" Visible=<%#Session("IsAddAllowed")%> AccessKey ="a"></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
												<asp:Label ID="hdnlblagencyid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.agencyid")%>'></asp:Label> 
													<asp:HyperLink ID="hledit" Runat="server" Visible='<%#Session("IsEditAllowed")%>' imageurl="../../images/icon-pencil.gif"></asp:HyperLink>
													
													
													<asp:imagebutton Runat="server" EnableViewState="False" ImageUrl="../../images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete"
														CommandName="Delete" CausesValidation="False" ID="cmddel"></asp:imagebutton>
												</itemtemplate>
											</asp:templatecolumn>
											
											
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Left" width="10.6%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column"  VerticalAlign=Top  width="10.6%" ></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="Linkbutton1" Runat="server" text="Agency Name" CommandArgument="Imagebutton1" OnClick="SortMe"
														CommandName="agencyname"></asp:LinkButton>
													<asp:ImageButton ID="Imagebutton1" Runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
														Visible="false" CommandArgument="Imagebutton1" CausesValidation="False" CommandName="agencyname" OnClick="SortMe"></asp:ImageButton> 
													
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="Label1"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "agencyname")%>' Runat="server" />
													<asp:Label ID="Label2" runat="server"  text='<%# DataBinder.Eval(Container, "DataItem.agencyname") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Left" width="8%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column"  VerticalAlign=Top  width="8%" ></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbCode" Runat="server" text="Code" CommandArgument="ibuser" OnClick="SortMe"
														CommandName="agencycode"></asp:LinkButton>
													<asp:ImageButton ID="ibuser" Runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
														Visible="false" CommandArgument="ibuser" CausesValidation="False" CommandName="agencycode" OnClick="SortMe"></asp:ImageButton> 
													
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lbluser"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "agencycode")%>' Runat="server" />
													<asp:Label ID="hdnuser" runat=server  text='<%# DataBinder.Eval(Container, "DataItem.agencycode") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
											
											
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Left" width="8%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column"  VerticalAlign=Top  width="8%" ></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbbranch" Runat="server" text="Type" CommandArgument="ibbranch" OnClick="SortMe"
														CommandName="agencytype" ></asp:LinkButton>
													<asp:ImageButton ID="ibbranch" Runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
														Visible="false" CommandArgument="ibbranch" CausesValidation="False" CommandName="agencytype" OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblbranch"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "agencytype")%>' Runat="server" />
													<asp:Label ID="hdnbranch" runat=server text='<%# DataBinder.Eval(Container, "DataItem.agencytype") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>										
										</columns>
									</asp:DataGrid>
								</td>
							</tr>
							<tr>
								<td valign="top" colspan="2" width="100%"><ba:pageposition id="PagePosition" 
                                        visible="True" runat="server" /></td>
							</tr>
							<tr>
								<td colspan="2"><asp:ValidationSummary ID="vsmessage" Runat="server" DisplayMode="List" EnableClientScript="True" HeaderText="We have found following Errors."
										ShowSummary="True"></asp:ValidationSummary></td>
							</tr>
							<tr>
								<td  vAlign="top" colSpan="2" align="left"><asp:Label ID="lblhotkey" Runat="server"></asp:Label></td>
							</tr>
						</table>
</asp:Content>

