<%@ Page Language="VB" AutoEventWireup="false" CodeFile="PendingPickup.aspx.vb" MasterPageFile="~/MPBASSMain.master"
    Inherits="BASS.PendingPickup" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="STOP" Src="~/UserControls/StopEntry.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Pending Pickup&nbsp;</font> 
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
                                                   <td class="smlheading" valign="top" width="20%">
                                                    From Date</td>
                                                <td class="smlheading" valign="top" width="20%">
                                                    To Date</td>
                                               
                                                                               
                                            
                                               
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
                                                
                                               <td valign="top" align="left" width="20%">
                                                    <asp:TextBox ID="txtfromdate" runat="server" CssClass="fr2"  Width =75px   MaxLength="10">	</asp:TextBox>
                                                   <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                                                        ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                                        ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="Dynamic" >                               
                                                    </asp:RegularExpressionValidator>
                                                </td>
                                                <td valign="top" align="left" width="20%">
                                                    <asp:TextBox ID="txttodate" runat="server" CssClass="fr2" Width =75px MaxLength="10">	</asp:TextBox>
                                                   <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                                                        ControlToValidate="txttodate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                                        ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="Dynamic">
                                                    </asp:RegularExpressionValidator>
                                                </td>
                                               <td>
												<asp:ImageButton Runat=server ID="ibsearch" AccessKey="S" ImageUrl="../images/search1.gif" AlternateText="Search"></asp:ImageButton>
											</td>
                                                <td></td>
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
								<td height="300" valign="top" colspan="2" bgcolor="#ffffff">
								<asp:DataGrid ID="dgcdp" DataKeyField="cdpid" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                                                        EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                                                        CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                                                        BorderColor="#ffffff" AllowPaging="True">
                                                        <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
                                                        <PagerStyle CssClass="smlheading"></PagerStyle>
                                                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                                                        <Columns>
                                                            <asp:TemplateColumn>
                                                                <HeaderStyle HorizontalAlign="Center" Width="10%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                                                                    <ItemStyle CssClass="grid-edit-column" Width="10%"></ItemStyle>
                                                                    
                                                                        <ItemTemplate>
                                                                     <img runat=server ID="imgdt" src="../Images/icon_Terminate.gif" style="CURSOR:hand" Visible ='<%#Session("ISIgnorePickup")%>' title ="Ignore Pickup"/>                                                                    
                                                                                                                                                                                      
                                                                                                                                    
                                                                    
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                            <asp:TemplateColumn>
                                                                <HeaderStyle HorizontalAlign="left"  CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                                                                </ItemStyle>
                                                                <HeaderTemplate>
                                                                    <asp:LinkButton ID="lbranch"  CausesValidation =false  runat="server" Text='Branch' CommandArgument="ibbranch"
                                                                        CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibbranch"  CausesValidation =false runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                        Visible="false" CommandArgument="ibbranch" CommandName="branchname" 
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                <asp:Label ID=lblbranchid runat =server Text='<%# DataBinder.Eval(Container.DataItem, "branchid")%>' Visible =false ></asp:Label>
                                                                <asp:Label ID=lblcustomerid runat =server Text='<%# DataBinder.Eval(Container.DataItem, "customerid")%>' Visible =false ></asp:Label>
                                                                <%--<asp:Label ID=lblpickupdate runat =server Text='<%# DataBinder.Eval(Container.DataItem, "pickupdate")%>' Visible =false ></asp:Label>--%>
                                                                <asp:Label ID="lblcdpid" Visible=false CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "cdpid")%>'  runat="server" />                                                                
                                                                    <asp:Label ID="lblbranch" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                             <asp:TemplateColumn Visible="true">
                                <HeaderStyle HorizontalAlign="Center" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbcust" runat="server" Text='Customer' CommandArgument="ibcust"
                                        CommandName="customername" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibcust" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CommandArgument="lbcust" CausesValidation="False" CommandName="customername"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label4" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <%--<asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Center" Width="75px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="75px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbatmid" runat="server" Text='Stop ID' CommandArgument="ibatmid"
                                        CommandName="stopdesc" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibatmid" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CommandArgument="lbatmid" CausesValidation="False" CommandName="stopdesc"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblatmid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stopdesc")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>--%>
                            <%--<asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Center" Width="150px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="150px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbaddress" runat="server" Text='BAIPL Stop' CommandArgument="ibaddress"
                                        CommandName="baiplid" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibaddress" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CommandArgument="lbaddress" CausesValidation="False" CommandName="baiplid"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label2" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stopname")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>--%>
                                                        <%--    <asp:TemplateColumn>
                                                                <HeaderStyle HorizontalAlign="left"  CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                                                                </ItemStyle>
                                                                <HeaderTemplate>
                                                                    <asp:LinkButton ID="lstopid" runat="server" Text='Stop ID' CausesValidation =false CommandArgument="ibstopid"
                                                                        CommandName="stopid" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibstopid" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                        Visible="false" CommandArgument="ibstopid" CommandName="stopid" CausesValidation="False"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblstopid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stopname")%>'
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>--%>
                                                          <%--  <asp:TemplateColumn>
                                                                <HeaderStyle HorizontalAlign="left"  CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                                                                </ItemStyle>
                                                                <HeaderTemplate>
                                                                    <asp:LinkButton ID="lcuststopid" runat="server" Text='Cust Stop ID' CausesValidation =false CommandArgument="ibcuststopid"
                                                                        CommandName="customerunid" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibcuststopid" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                        Visible="false" CommandArgument="ibcuststopid" CommandName="customerunid" CausesValidation="False"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblcuststopid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "customerunid")%>'
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>--%>
                                                            <asp:TemplateColumn>
                                                                <HeaderStyle HorizontalAlign="left"  CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                                                                </ItemStyle>
                                                                <HeaderTemplate>
                                                                    <asp:LinkButton ID="lstopname" runat="server" Text='Stop Name' CausesValidation =false CommandArgument="ibstopname"
                                                                        CommandName="stopdesc" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibstopname" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                        Visible="false" CommandArgument="ibstopname" CommandName="stopdesc" CausesValidation="False"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblstopname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stopname")%>'
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                            
                                                            <asp:TemplateColumn>
                                                                <HeaderStyle HorizontalAlign="left"  CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                                                                </ItemStyle>
                                                                <HeaderTemplate>
                                                                    <asp:LinkButton ID="lpickupdate" runat="server" Text='Pick-up Date' CausesValidation =false CommandArgument="ibpickupdate"
                                                                        CommandName="pickupdate" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibpickupdate" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                        Visible="false" CommandArgument="ibpickupdate" CommandName="pickupdate" CausesValidation="False"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblpickupdate" CssClass="normalTextSmaller" Text='<%#GetDate(DataBinder.Eval(Container,"DataItem.pickupdate"))%>'
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                           
                                                           <asp:TemplateColumn>
                                                                <HeaderStyle HorizontalAlign="right"  CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="right"  VerticalAlign="Top" CssClass="grid-first-item">
                                                                </ItemStyle>
                                                                <HeaderTemplate>
                                                                    <asp:LinkButton ID="lphy" runat="server" Text='Batch'  CausesValidation =false CommandArgument="ibphy"
                                                                        CommandName="batchnumber" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibphy" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                        Visible="false" CommandArgument="ibphy" CommandName="batchnumber" CausesValidation="False"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                
                                                                <asp:Label ID="lblbatchid" Visible=false  CssClass="normalTextSmaller" Text="Batch Not Generated" runat =server ></asp:Label>
                                                                  <asp:DropDownList ID=ddlbatch  runat =server CssClass="fr2"  Width =90% DataTextField="batchnumber"
                                                        DataValueField="batchmasterid"></asp:DropDownList> 
                                    
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                    
                                                        </Columns>
                                                    </asp:DataGrid>
                                                           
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
                                                           
                                                            <td valign="top" align="center" colspan="4">
                                                                <input id="lbPending"  type="submit" value="Add Pickup to Batch"  name="lbsubmit"   
                                                                    runat="server" />                                                                
                                                                <input  id="btnclose" type=button   value="Close" accesskey="c" onclick="javascript:window.close();"/>
                                                            </td>
                                                           
                                                        </tr>
                                                        </table> 
                                                        </td> 
                                                        </tr> 
                                                         <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
							
							<tr>
								<td  vAlign="top" colSpan="2" align="center"><!--#Include virtual="../includes/hotkeylist.inc"--></td>
							</tr>			
						</table>
</asp:Content>
