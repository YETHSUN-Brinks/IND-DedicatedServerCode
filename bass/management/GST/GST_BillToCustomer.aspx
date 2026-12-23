<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>

<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="GST_BillToCustomer.aspx.vb" Inherits="BASS.GST_BillToCustomer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Billing Customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Billing Customer Details</font> 
                		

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
										    								     
											<td class="smlheading" valign="top" width="15%">Customer Name </td>										     
											<td class="smlheading" valign="top" width="15%">StateName</td>
											<td class="smlheading" valign="top" width="15%">GSTIN </td>
											<td class="smlheading" valign="top" width="10%">PAN </td>
										
											
											
											
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
																																					
											<td valign="top">
                                            	<asp:dropdownlist id="ddlCustomerName" DataTextField="billtocustomer" DataValueField="billtocustomerid"  Runat="server" Width="250px" AutoPostBack="true" ValidationGroup="ValidateMe" 	></asp:dropdownlist>&nbsp;	
                                                <asp:requiredfieldvalidator id="Requiredfieldvalidator2" Runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlCustomerName" 
											ErrorMessage="Please enter Customer name" Display="Dynamic"></asp:requiredfieldvalidator>			
												<%--<asp:TextBox ID="txtnetwork"   Runat="server"  CssClass="fr2" MaxLength =50> 	</asp:TextBox>--%>
											</td>	
											<td valign="top">
                                                   <asp:dropdownlist id="ddlstatename" DataTextField="statename" DataValueField="stateid" Runat="server" Width="200px"	CssClass="fr2"></asp:dropdownlist>&nbsp;											
																
											</td>
											<td valign="top">
												<asp:textbox id="txtGSTIN" Runat="server" CssClass="fr2" MaxLength="20"></asp:textbox>
											</td>											
												
											<td valign="top">
												<asp:textbox id="txtPAN" Runat="server" CssClass="fr2" MaxLength="20"></asp:textbox>
											</td>									
											<td valign="top">
													<asp:ImageButton Runat="server" ID="ibsearch" ImageUrl="../../images/search1.gif" AlternateText="Search" AccessKey ="S"></asp:ImageButton>	
											</td>	
                                         
											<td>
												<%--<asp:ImageButton Runat=server ID="ibsearch" ImageUrl="../../images/search1.gif" AlternateText="Search" AccessKey ="S"></asp:ImageButton>--%>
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
								<td align=left  height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
									<asp:DataGrid ID="dgcit" Runat="server" Width="100%"  DataKeyField="billtocustomerid" HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" width="100px" ></itemstyle>
												<HeaderTemplate>												
                                                
												 <asp:HyperLink ID="hladd" Runat="server" NavigateUrl='GST_EditBillToCustomer.aspx?flg=1'  ImageUrl="../../images/new.gif" Visible=<%#Session("IsAddAllowed")%> AccessKey ="A"  ></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
														<asp:Label ID="hdnlbllocid" Runat="server" Visible="False" text='<%#DataBinder.Eval(Container, "DataItem.billtocustomerid")%>'></asp:Label>
													<asp:HyperLink ID="hledit" Runat="server" Visible=<%#Session("IsEditAllowed")%> imageurl="../../images/icon-pencil.gif" AccessKey ="E"></asp:HyperLink>
													<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
													<asp:imagebutton Runat="server" EnableViewState="False" ImageUrl="../../images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete" CausesValidation="False" ID="cmddel" ></asp:imagebutton>
												</itemtemplate>
											</asp:templatecolumn>	
											
									
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="180px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="180px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblEntityName" Runat="server" text='Entity Name' CommandArgument="lblEntityName" CommandName="billtocustomer"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibcustname" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibcustname" CausesValidation=False CommandName="billtocustomer" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblcustname" CssClass="normalTextSmaller" runat="server" text='<%# DataBinder.Eval(Container, "DataItem.billtoCustomer")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>															
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="125px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="125px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbStateName" Runat="server" text='State Name' CommandArgument="ibStateName" CommandName="StateName"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibStateName" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibcountryname" CausesValidation=False CommandName="countryname" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" text='<%# DataBinder.Eval(Container, "DataItem.statename")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>																	
											
											
				<%--							<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="125px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="125px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblStatecode" Runat="server" text='State Code' CommandArgument="ibstatecode" CommandName="cityname"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibstatecode" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibstatecode" CausesValidation=False CommandName="cityname" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label5" CssClass="normalTextSmaller" runat="server" text='<%# DataBinder.Eval(Container, "DataItem.Statecode")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>--%>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="125px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="125px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblAddress" Runat="server" text='Bank Address' CommandArgument="ibAddress" CommandName="address"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibAddress" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibAddress" CausesValidation=False CommandName="statename" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label6" CssClass="normalTextSmaller" runat="server" text='<%# DataBinder.Eval(Container, "DataItem.address")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>	
											
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="25px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblGSTIN" Runat="server" text='GSTIN' CommandArgument="ibGSTIN" CommandName="phone"   OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibGSTIN" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibGSTIN" CausesValidation=False CommandName="phone" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>													
													<asp:Label ID="lblGSTIN" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.GSTIN")%>' Visible=True  />
												</itemtemplate>
											</asp:templatecolumn>											
											
												<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="25px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblPAN" Runat="server" text='PAN' CommandArgument="ibPAN" CommandName="phone"   OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibPAN" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibPAN" CausesValidation=False CommandName="phone" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>													
													<asp:Label ID="lblPAN1" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.PAN")%>' Visible=True  />
												</itemtemplate>
											</asp:templatecolumn>	
                                            


                                            <asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="25px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblBankName" Runat="server" text='Bank Name' CommandArgument="ibBankdetails" CommandName="BankName"   OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibBankNames" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibBankdetails" CausesValidation=False CommandName="BankName" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>													
													<asp:Label ID="lblBankName" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.BankName")%>' Visible=True  />
												</itemtemplate>
											</asp:templatecolumn>


                                            <asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="25px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblAccountNo" Runat="server" text='Account No' CommandArgument="ibAccNo" CommandName="AccountNo"   OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibAccountNo" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibBankdetails" CausesValidation=False CommandName="AccountNo" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>													
													<asp:Label ID="lblAccountNo" CssClass="normalTextSmaller" runat="server" text='<%# DataBinder.Eval(Container, "DataItem.AccountNo")%>' Visible=True  />
												</itemtemplate>
											</asp:templatecolumn>

                                            <asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="25px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblIFSCCd" Runat="server" text='IFSC Code' CommandArgument="ibIFSCCd" CommandName="IFSCCd"   OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibIFSCCd" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibIFSCCd" CausesValidation=False CommandName="phone" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>													
													<asp:Label ID="lblIFSCCd" CssClass="normalTextSmaller" runat="server" text='<%# DataBinder.Eval(Container, "DataItem.IFSCCd")%>' Visible=True  />
												</itemtemplate>
											</asp:templatecolumn>
                                          


                                            	<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="25px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblBankDetails" Runat="server" text='Bank Details' CommandArgument="ibBankdetails" CommandName="phone"   OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibBankdetails" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibBankdetails" CausesValidation=False CommandName="phone" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>													
													<asp:Label ID="lblBankDetails3" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.BankDetails")%>' Visible=True  />
												</itemtemplate>
											</asp:templatecolumn>	
                                            
                                            <%--	<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="25px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblGSTRating" Runat="server" text='GST compliance Rating' CommandArgument="ibGSTRating" CommandName="phone"   OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibGSTRating" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibGSTRating" CausesValidation=False CommandName="phone" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>													
													<asp:Label ID="Label4" CssClass="normalTextSmaller" runat="server" text='<%# DataBinder.Eval(Container, "DataItem.BankDetails")%>' Visible=True  />
												</itemtemplate>
											</asp:templatecolumn>	--%>									
													
                                                    	<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="25px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblGSTRating" Runat="server" text='GST  Registered' CommandArgument="ibGSTRegistered" CommandName="phone"   OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibGSTRegistered" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibGSTRegistered" CausesValidation=False CommandName="phone" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>													
													<asp:Label ID="Label42" CssClass="normalTextSmaller" runat="server" text='<%# DataBinder.Eval(Container, "DataItem.GSTRegister")%>' Visible=True  />
												</itemtemplate>
											</asp:templatecolumn>							
									</Columns>
									</asp:DataGrid>
									
								</td>
							</tr>
							
							<tr><td valign=top colspan=2 width="100%"><ba:pageposition id="PagePosition" 
                                    visible=True runat=server /></td></tr>
							<tr>
								<td colspan="2"><asp:ValidationSummary ID="vsmessage" Runat="server" DisplayMode="List" EnableClientScript="True" HeaderText="We have found following Errors." ShowSummary="True"></asp:ValidationSummary></td>
							</tr>
						<tr>
									<td  vAlign="top" colSpan="2" align="center"></td>
							</tr>

						</table>

</asp:Content>

