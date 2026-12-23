<%@ Page Language="VB" AutoEventWireup="false" CodeFile="PendingStopWin.aspx.vb" Inherits="BASS.PendingStopWin" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="STOP" Src="~/UserControls/StopEntry.ascx" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Pending Stop</title>
     <LINK id="LINK1" href="../Css/Styles.css" type="text/css"  runat=server rel="stylesheet">
         <!-- #Include virtual="../js/global.js" -->
</head>
<body topmargin="0" leftmargin="0" >
<script language=javascript >
function CheckTodate()
{

var fromdate=document.getElementById('<%=txtfromdate.ClientID%>')
//if(fromdate.value==""){
//alert("Please Enter Date");
//return false;
//}
if(fromdate.value != ""){
if(getdateValidationGT('<%=txtfromdate.ClientID%>','Pickup ')==false){
return false;
}
   
}
if (Page_ClientValidate() == true){				
			return true;
		}else{
			return false;
		} 
		return true;
}
</script>

    <form id="form1" runat="server" >    
    
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>
													
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
											<td class="smlheading" valign="top" width="30%">Branch Name</td>
											<td class="smlheading" valign="top" width="30%">Customer Name</td>
											<td class="smlheading" valign="top" width="15%">Stop Id</td>
											<td class="smlheading" valign="top" width="15%">CustStop ID</td>
											<td class="smlheading" valign="top" width="15%">Stop Name</td>
											<td class="smlheading" valign="top" width="20%">Date</td>
											
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											<td valign="top">
											<asp:dropdownlist ID="ddlbranch" Runat="server"   Width =98% CssClass="fr2"  DataTextField="branchname" DataValueField="branchid" AutoPostBack =true ></asp:dropdownlist>
											</td> 
											<td valign="top">
											<asp:dropdownlist ID="ddlcustname" Runat="server" Width =98% CssClass="fr2"  DataTextField="customername" DataValueField="customerid"></asp:dropdownlist>
											</td>
											<td valign="top">
											<asp:TextBox ID="txtstopid" Runat="server"  CssClass="fr2"  Width =75px MaxLength ="10">	</asp:TextBox>											
											</td> 
											<td valign="top">
											<asp:TextBox ID="txtcuststopid" Runat="server"  Width =75px CssClass="fr2" MaxLength ="10">	</asp:TextBox>											
											</td>
											<td valign="top">
											<asp:TextBox ID="txtstopname" Runat="server"  Width =75px CssClass="fr2" MaxLength ="10">	</asp:TextBox>											
											</td>
											<td valign="top">
											<asp:TextBox ID="txtfromdate" Runat="server" CssClass="fr2" Width =75px MaxLength ="10">	</asp:TextBox> 	 										
											<asp:RequiredFieldValidator ID="rfvaddress" runat="server"
                        CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter Date"
                        ControlToValidate="txtfromdate"></asp:RequiredFieldValidator>
									        <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display=Dynamic >
                            </asp:RegularExpressionValidator>
                            </td>
											
											<td>
												<asp:ImageButton Runat="server" ID="ibsearch"  ImageUrl="../images/search1.gif" AlternateText="Search" AccessKey ="s"></asp:ImageButton>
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
								<td align="left"  height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
									<asp:DataGrid ID="dgcdp" DataKeyField="stopid" Runat="server" Width="100%"  HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True"  Width="80px" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="5%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" width="5%" ></itemstyle>
												<itemtemplate>
												 <asp:HyperLink ID="hladd" runat="server" ImageUrl="../Images/new.gif" Visible ='<%#Session("IsAddAllowed")%>'></asp:HyperLink>
											    </itemtemplate>
											</asp:templatecolumn>	
											
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="left"   cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left"   VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
												
														<asp:LinkButton ID="lbranch" Runat=server text='Branch' CommandArgument="ibbranch"  CommandName="branchname" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibbranch" Runat=server AlternateText="Sort" ImageUrl="../images/up.gif" Visible=false CommandArgument="ibbranch"  CommandName="branchname" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
												<asp:Label ID="lblbranchid" Visible=false CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchid")%>'  runat="server" />                                                                
												<asp:Label ID="lbstopid" Visible=false CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stopid")%>'  runat="server" />                                                                
												<asp:Label ID="lblcustomerid" Visible=false CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "customerid")%>'  runat="server" />
												<asp:Label ID="lblbilltocustomerid" Visible=false CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "billtocustomerid")%>'  runat="server" />
													<asp:label ID="lblbranch"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>' Runat="server" />
													</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="left"  cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lcustname" Runat=server text='Customer Name' CommandArgument="ibcustname"  CommandName="customername" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibcustname" Runat=server AlternateText="Sort" ImageUrl="../images/up.gif" Visible=false CommandArgument="ibcustname"  CommandName="customername" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblcustname"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "customername")%>' Runat="server" />
													</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="left"   cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left"   VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lstopid" Runat=server text='Stop ID' CommandArgument="ibstopid"  CommandName="stopid" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibstopid" Runat=server AlternateText="Sort" ImageUrl="../images/up.gif" Visible=false CommandArgument="ibstopid"  CommandName="stopid" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblstopid"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "brinksstopid")%>' Runat="server" />
													</itemtemplate>
											</asp:templatecolumn>
										<asp:templatecolumn>
												<headerstyle horizontalalign="left"  cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left"   VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="custunid" Runat=server text='Customer Stop Id' CommandArgument="ibcustunid"  CommandName="customerunid" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibcustunid" Runat=server AlternateText="Sort" ImageUrl="../images/up.gif" Visible=false CommandArgument="ibcustunid"  CommandName="customerunid" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblcustunid"  CssClass="normalTextSmaller" Text='<%#DataBinder.Eval(Container,"DataItem.customerunid")%>' Runat="server" />
													</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="left"   cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left"   VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lstopname" Runat=server text='Stop Name' CommandArgument="ibstopname"  CommandName="stopdesc" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibstopname" Runat=server AlternateText="Sort" ImageUrl="../images/up.gif" Visible=false CommandArgument="ibstopname"  CommandName="stopdesc" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblstopname"  CssClass="normalTextSmaller" Text='<%#DataBinder.Eval(Container,"DataItem.stopdesc")%>' Runat="server" />
													</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="left"  Width="10%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="10%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="accountno" Runat=server text='Account No.' CommandArgument="ibcustunid"  CommandName="accountno" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibaccountno" Runat=server AlternateText="Sort" ImageUrl="../images/up.gif" Visible=false CommandArgument="ibaccountno"  CommandName="accountno" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblaccountno" Width="10%"  CssClass="normalTextSmaller" Text='<%#DataBinder.Eval(Container,"DataItem.accountno")%>' Runat="server" />
													</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="left"  Width="10%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="10%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="hierarchycode" Runat=server text='Hierarchy Code' CommandArgument="ibhierarchycode"  CommandName="hierarchycode" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibhierarchycode" Runat=server AlternateText="Sort" ImageUrl="../images/up.gif" Visible=false CommandArgument="ibhierarchycode"  CommandName="hierarchycode" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblhierarchycode" Width="10%"  CssClass="normalTextSmaller" Text='<%#DataBinder.Eval(Container,"DataItem.hierarchycode")%>' Runat="server" />
													</itemtemplate>
											</asp:templatecolumn>										
							
									</Columns>
									</asp:DataGrid>
									
								</td>
							</tr>
							
										  <tr>
            <td colspan="2">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="10%" colspan="5">
                            &nbsp;</td>
                        <td width="60%">
                            <BA:PagePosition id="PagePosition" visible=True runat=server />
                        </td>
                       
                    </tr>
                </table>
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
							<td  align ="center" valign="top" colspan="3" >
							 <input  id="btnclose" type="button"   value="Close" accesskey="c" onclick="javascript:window.close();"/>
							</td>

			</tr>
            <tr>
                  <td  align="left" valign="top" colspan="3" >
                         <asp:Label runat="server" Text="Remarks :" ForeColor="Red" Font-Bold="true"  /> &nbsp
                         <asp:label runat="server"  Text="All Stops which are not  assigned to route" Font-Bold="true"   />
							 
				   </td>
            </tr>
						</table>

    </form>
</body>
</html>
