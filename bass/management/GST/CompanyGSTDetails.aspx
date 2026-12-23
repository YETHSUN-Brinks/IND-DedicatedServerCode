<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="CompanyGSTDetails.aspx.vb" Inherits="CompanyGSTDetails" %>

<asp:Content ID="Content1"  runat="server" ContentPlaceHolderID="CPH1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Billing Customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Billing Customer Details</font> 
                													
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
   
    <script type = "text/javascript">
        function Confirm() {
            var confirm_value = document.createElement("INPUT");
            confirm_value.type = "hidden";
            confirm_value.name = "confirm_value";
            if (confirm("Do you want to delete this entry?")) {
                confirm_value.value = "Yes";
            } else {
                confirm_value.value = "No";
            }
            document.forms[0].appendChild(confirm_value);
        }
    </script>
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
										    								     
											<td class="smlheading" valign="top" width="15%">Customer Name </td>										     
										<%--	<td class="smlheading" valign="top" width="15%">City</td>--%>
											<td class="smlheading" valign="top" width="15%">State </td>
										<%--	<td class="smlheading" valign="top" width="10%">Zone </td>
											<td class="smlheading" valign="top" width="15%">Country </td>--%>
											<td class="smlheading" valign="top" width="15%">GSTIN </td>
                                            <td class="smlheading" valign="top" width="15%">PAN No. </td>
                                             <td class="smlheading" valign="top" width="15%">Account No. </td>
											 <td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
                                          
											
											
										</tr>
										<tr>
																																					
											<td valign="top">
												<asp:TextBox ID="txtCompanyName"   Runat="server"  CssClass="fr2" MaxLength =50> 	</asp:TextBox>
											</td>	
											
											<td valign="top">
												<asp:dropdownlist id="ddlstatename" DataTextField="statename" DataValueField="stateid" Runat="server"	CssClass="fr2"></asp:dropdownlist>&nbsp;											
											</td>
                                            <td valign="top">
												<asp:TextBox ID="txtgstin"   Runat="server"  CssClass="fr2" MaxLength =50> 	</asp:TextBox>
											</td>	
                                            <td valign="top">
												<asp:TextBox ID="txtpan"   Runat="server"  CssClass="fr2" MaxLength =50> 	</asp:TextBox>
											</td>	
                                            <td valign="top">
												<asp:TextBox ID="txtaccountno"   Runat="server"  CssClass="fr2" MaxLength =50> 	</asp:TextBox>
											</td>	
                                           		  <td>
												<asp:ImageButton Runat="server" ID="ibsearch" ImageUrl="~/Images/search1.gif" AlternateText="Search" AccessKey ="S"></asp:ImageButton>
											</td>									
										<%--	<td valign="top">
												<asp:dropdownlist id="ddlGSTIN" DataTextField="cityname" DataValueField="cityid" Runat="server"	CssClass="fr2"></asp:dropdownlist>&nbsp;											
											</td>	
											<td valign="top">
												<asp:dropdownlist id="ddlzonename" DataTextField="zonename" DataValueField="zoneid" Runat="server"	CssClass="fr2" ></asp:dropdownlist>&nbsp;											
											</td>									
											<td valign="top">
												<asp:dropdownlist id="ddlcountryname" DataTextField="countryname" DataValueField="countryid" Runat="server"	CssClass="fr2"></asp:dropdownlist>&nbsp;											
											</td>	
											
											<td>
												<asp:ImageButton Runat=server ID="ibsearch" ImageUrl="../../../images/search1.gif" AlternateText="Search" AccessKey ="S"></asp:ImageButton>
											</td>--%>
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
								
                                	<asp:DataGrid ID="dgcomapnystateGST" Runat="server" Width="100%"  DataKeyField="CompanyId" HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="50px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" width="50px" ></itemstyle>
												<HeaderTemplate>												
												 <asp:HyperLink ID="hladd" Runat="server" NavigateUrl='CompanyMaster.aspx?flg=1' ImageUrl="~/Images/new.gif"   AccessKey ="A"></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
														<asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.CompanyId")%>' ></asp:Label>
													<asp:HyperLink ID="hledit" Runat="server"  imageurl="~/Images/icon-pencil.gif" NavigateUrl='<%# string.Format("CompanyMaster.aspx?flg={0}&CompanyId={1}&Stateid={2}",
                   2, HttpUtility.UrlEncode(Eval("CompanyId").ToString()), HttpUtility.UrlEncode(Eval("Stateid").ToString())) %>'  AccessKey ="E"></asp:HyperLink>
													<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
													<asp:imagebutton Runat="server" EnableViewState=False ImageUrl="~/Images/icon-delete.gif"   AlternateText="Delete" CommandName="Delete" CausesValidation="False" ID="cmddel" OnClientClick = "Confirm()" ></asp:imagebutton>
												</itemtemplate>
											</asp:templatecolumn>	
											
									
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="120px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="120px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbcustname" Runat=server text='Company Name' CommandArgument="CompanyName" CommandName="CompanyName" ></asp:LinkButton>
													<%--<asp:ImageButton ID="ibcustname" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibcustname" CausesValidation=False CommandName="billtocustomer" OnClick="sortme"></asp:ImageButton>--%>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="CompanyName" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.CompanyName")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>															
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="110px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="110px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblstateid" Runat=server text='State' CommandArgument="Stateid" CommandName="Stateid"  ></asp:LinkButton>
												<%--	<asp:ImageButton ID="istateid" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibcountryname" CausesValidation=False CommandName="countryname" OnClick="sortme"></asp:ImageButton>--%>
												</HeaderTemplate>
												<itemtemplate>

                                                <asp:Label ID="Label2" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.Stateid")%>' Visible= false />
													<asp:Label ID="Label1" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.Statename")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>																	
											
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="140px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="140px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblAddress" Runat="server" text='Address' CommandArgument="iAddress" CommandName="Address"   ></asp:LinkButton>
													<%--<asp:ImageButton ID="iAddress" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibcityname" CausesValidation=False CommandName="cityname" OnClick="sortme"></asp:ImageButton>--%>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label5" CssClass="normalTextSmaller" runat="server"  text='<%# DataBinder.Eval(Container, "DataItem.Address")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>
											
												
											
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="25px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblgstin" Runat=server text='GSTIN' CommandArgument="GSTIN" CommandName="GSTIN"   ></asp:LinkButton>
													<%--<asp:ImageButton ID="ibtelephone" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibtelephone" CausesValidation=False CommandName="phone" OnClick="sortme"></asp:ImageButton>--%>
												</HeaderTemplate>
												<itemtemplate>													
													<asp:Label ID="Label4" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.GSTIN")%>' Visible=True  />
												</itemtemplate>
											</asp:templatecolumn>											
											
												<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="125px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="125px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblPAN" Runat=server text='PAN' CommandArgument="PAN" CommandName="PAN"   ></asp:LinkButton>
													<%--<asp:ImageButton ID="ibstatename" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibstatename" CausesValidation=False CommandName="statename" OnClick="sortme"></asp:ImageButton>--%>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Lblpan" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.PAN")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>										
										
                                        <asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="125px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="125px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblBank" Runat=server text='Account Number' CommandArgument="AccountNo" CommandName="AccountNo"   ></asp:LinkButton>
													<%--<asp:ImageButton ID="ibstatename" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibstatename" CausesValidation=False CommandName="statename" OnClick="sortme"></asp:ImageButton>--%>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Lblbankdetails" CssClass="normalTextSmaller" runat="server" text='<%# DataBinder.Eval(Container, "DataItem.AccountNo")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>
                                            <asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="50px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="Center"  Width="50px"  VerticalAlign="Top"   cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblRating" Runat="server" text='GST Compliance Rating' CommandArgument="GSTComplianceRating" CommandName="GSTComplianceRating"  ></asp:LinkButton>
													<%--<asp:ImageButton ID="ibstatename" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibstatename" CausesValidation=False CommandName="statename" OnClick="sortme"></asp:ImageButton>--%>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblgstrating" CssClass="normalTextSmaller" runat="server" text='<%# DataBinder.Eval(Container, "DataItem.GSTComplianceRating")%>'   />
												</itemtemplate>
											</asp:templatecolumn>									
									</Columns>
									</asp:DataGrid>
                                    </ContentTemplate>
								</asp:UpdatePanel>	
								</td>
							</tr>
							
								<tr><td valign=top colspan=2 width="100%"><BA:PagePosition id="PagePosition" visible=True runat=server /></td></tr>


							<tr>
								<td colspan="2"><asp:ValidationSummary ID="vsmessage" Runat="server" DisplayMode="List" EnableClientScript="True" HeaderText="We have found following Errors." ShowSummary="True"></asp:ValidationSummary></td>
							</tr>
						<tr>
									<td  vAlign="top" colSpan="2" align="center"> </td>
							</tr>

						</table>
</asp:Content>

