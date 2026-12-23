<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Ignorelisting.aspx.vb" Inherits="BASS.Ignorelist"
    MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="STOP" Src="~/UserControls/StopEntry.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Stop Entry&nbsp;</font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">

       

    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
    <tr>
								<td height="1"  bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>
    <tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
											 <td class="smlheading" valign="top" width="30%">
                                                    Branch </td>
                                                <td class="smlheading" valign="top" width="30%">
                                                    Customer </td>
                                                     <td class="smlheading" valign="top" width="30%">
                                                   Bill Customer</td>
                                                <td class="smlheading" valign="top" width="10%">
                                                    Pickup date</td>
                                                                                  
                                            
                                               
											<td><asp:Label ID="lblsearch" Runat="server"   Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										
										<tr>
										<td valign="top" align="left" width="30%">
                                                    <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2"  Width =90% DataTextField="branchname"
                                                        DataValueField="branchid" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                    
                                                </td>
                                                  <td valign="top" align="left" width="30%">
                                                    <asp:DropDownList ID="ddlcustname" runat="server" CssClass="fr2" Width =90%  DataTextField="customername"
                                                        DataValueField="customerid">
                                                    </asp:DropDownList>
                                                </td>
                                                <td valign="top" align="left" width="30%">
                                                <asp:DropDownList ID="ddlbilltocust" runat="server" CssClass="fr2" Width =90% DataTextField="billtocustomer"
                                                        DataValueField="billtocustomerid">                               
                                                </asp:DropDownList>
                                                  
                                                </td>
                                                <td valign="top" align="left" width="10%">
                                                    <asp:TextBox ID="txtpickupdate" runat="server" CssClass="fr2"  Width =75px  MaxLength="10">	</asp:TextBox>
                                                   

                                                </td>
                                               
                                              
                                                  
											<td>
												<asp:ImageButton Runat=server ID="ibsearch" AccessKey="S" ImageUrl="../images/search1.gif" AlternateText="Search"></asp:ImageButton>
											</td>
                                             </tr>
                                             
                                          
											
									</table>
								</td>
							</tr>
        <tr>
            <td height="300" valign="top" colspan="2" bgcolor="#ffffff">
                <asp:DataGrid ID="dgcdp" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True" DataKeyField ="cdpid">
                    <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                              </HeaderStyle>
                               <HeaderTemplate>
                                <asp:HyperLink ID="hladd" AccessKey="A" runat="server" NavigateUrl='AddIgnorePickup.aspx?flg=1'
                                    ImageUrl="../images/new.gif" Visible='<%#Session("ISIgnorePickup")%>'></asp:HyperLink>
                            </HeaderTemplate>
                            <ItemStyle CssClass="grid-edit-column" Width="10%"></ItemStyle>
                            <ItemTemplate>
                                 <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="~/Images/callback.gif"
                                    Visible='<%#Session("ISRollBackPickup")%>' AlternateText="RollBack" CommandName="Delete"
                                    CausesValidation="False" ID="cmddel"></asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbranch" CausesValidation="false" runat="server" Text='Branch '
                                    CommandArgument="ibbranch" CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbranch" CausesValidation="false" runat="server" AlternateText="Sort"
                                    ImageUrl="../images/up.gif" Visible="false" CommandArgument="ibbranch" CommandName="branchname"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblcdpid" Visible="false" CssClass="normalTextSmaller" runat="server" />
                                <asp:Label ID="lblbranch" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                     <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lstopname" runat="server" Text='Customer ' CausesValidation="false"
                                    CommandArgument="ibstopname" CommandName="customername" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibstopname" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibstopname" CommandName="customername" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblstopname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "customername")%>' />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lstopid" runat="server" Text='Stop Name' CausesValidation="false"
                                    CommandArgument="ibstopid" CommandName="stopname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibstopid" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibstopid" CommandName="stopname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblstopid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "stopname")%>' />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lcuststopid" runat="server" Text='Pickup Date' CausesValidation="false"
                                    CommandArgument="ibcuststopid" CommandName="pickupdate" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibcuststopid" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibcuststopid" CommandName="pickupdate" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblcuststopid" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container.DataItem, "pickupdate"))%>' />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                      
                    </Columns>
                </asp:DataGrid>
                <div id="oDiv" style="left: 100px; visibility: hidden; position: absolute; top: 4px;">
                </div>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsmessage" CssClass="normalTextSmaller" runat="server"
                    DisplayMode="BulletList" EnableClientScript="True" HeaderText="We have found following Errors."
                    ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="100%" valign="bottom">
                            <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                <tr>
                                    <td width="100%">
                                        <BA:PagePosition ID="PagePosition" Visible="True" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="4">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td valign="top" align="left" colspan="4">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
