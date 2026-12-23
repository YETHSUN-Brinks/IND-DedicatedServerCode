<%@ Page Language="VB" AutoEventWireup="false" CodeFile="CompleteStopWin.aspx.vb" Inherits="BASS.CompleteStopWin" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="STOP" Src="~/UserControls/StopEntry.ascx" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Complete Stop</title>
     <LINK id="LINK1" href="../Css/Styles.css" type="text/css"  runat=server rel="stylesheet">
         <!-- #Include virtual="../js/global.js" -->
</head>

<body topmargin="0" leftmargin="0" >
<script language=javascript >
function CheckTodate()
{

var fromdate=document.getElementById('<%=txtfromdate.ClientID%>')
var todate=document.getElementById('<%=txttodate.ClientID%>')


if(fromdate.value != ""){
if(getdateValidationGT ('<%=txtfromdate.ClientID%>','From ')==false){
return false;
}     
if(fromdate.value != "" && todate.value=="")
{
alert("Please Enter a To date")

todate.focus();
return false;
}
}
if(todate.value != ""){
if(getdateValidationGT ('<%=txttodate.ClientID%>','To ')==false){
return false;
}     
if(todate.value != "" && fromdate.value=="")
{
alert("Please Enter From date")
fromdate.focus();
return false;
}
}
if (Page_ClientValidate() == true){				
			return true;
		}else{
			return false;
		} 
		return true;}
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
											<td class="smlheading" valign="top" width="30%">Branch </td>
											<td class="smlheading" valign="top" width="30%">Customer</td>
											<td class="smlheading" valign="top" width="15%">Stop Id</td>
											<td class="smlheading" valign="top" width="35%">CustStop ID</td>
											<td class="smlheading" valign="top" width="20%">Stop Name</td>
											<td class="smlheading" valign="top" width="20%">From Date</td>
											<td class="smlheading" valign="top" width="20%">To  Date</td>
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											<td valign="top">
											<asp:dropdownlist ID="ddlbranch" Runat="server"  Width =99% CssClass="fr2" DataTextField="branchname" DataValueField="branchid" AutoPostBack =true ></asp:dropdownlist>
											</td> 
											<td valign="top">
											<asp:dropdownlist ID="ddlcustname" Runat="server"   Width =99% CssClass="fr2" DataTextField="customername" DataValueField="customerid"></asp:dropdownlist>
											</td>
											<td valign="top">
											<asp:TextBox ID="txtstopid" Runat="server"   Width =75px CssClass="fr2" MaxLength ="10">	</asp:TextBox>											
											</td>
											<td valign="top">
											<asp:TextBox ID="txtcuststopid" Runat="server"  Width =75px CssClass="fr2" MaxLength ="10">	</asp:TextBox>											
											</td>
											<td valign="top">
											<asp:TextBox ID="txtstopname" Runat="server"  Width =75px CssClass="fr2" MaxLength ="10">	</asp:TextBox>											
											</td>
											<td valign="top">
											<asp:TextBox ID="txtfromdate" Runat="server"  Width =75px CssClass="fr2" MaxLength ="10">	</asp:TextBox> 	 										
									
									<asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"  ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display=Dynamic > </asp:RegularExpressionValidator>
											</td>
											<td valign="top">
											<asp:TextBox ID="txttodate" Runat="server"   Width =75px CssClass="fr2" MaxLength ="10">	</asp:TextBox>	
															<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txttodate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display=Dynamic >
                            </asp:RegularExpressionValidator>
											</td> 
											<td>
												<asp:ImageButton Runat=server ID="ibsearch" ImageUrl="../images/search1.gif" AlternateText="Search" AccessKey ="s"></asp:ImageButton>
											</td>
										</tr>
									</table>
								</td></tr> 
							
							<tr>
								<td height="1" colspan="2" valign="top" bgcolor="#ffffff"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
							</tr>
							<tr>
								<td height="1" colspan="2" bgcolor="#000000" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
							</tr>
							<tr>
								<td align=left  height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
									<asp:DataGrid ID="dgcdp" DataKeyField="stopid" Runat="server" Width="100%"  HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True"  Width="80px" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
														
											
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
                                                                <asp:Label ID="lblcdpid" Visible=false CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "cdpid")%>'  runat="server" />                                                                
                                                                    <asp:Label ID="lblbranch" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                            <asp:TemplateColumn>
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
                                                            </asp:TemplateColumn>
                                                            <asp:TemplateColumn>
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
                                                            </asp:TemplateColumn>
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
                                                                    <asp:Label ID="lblstopname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stopdesc")%>'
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
                                                                    <asp:LinkButton ID="ldslip" runat="server" Text='Slip Amt' CausesValidation =false CommandArgument="ibdslip"
                                                                        CommandName="TotalAmtDS" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibdslip" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                        Visible="false" CommandArgument="ibdslip" CommandName="TotalAmtDS" CausesValidation="False"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lbldslip" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "TotalAmtDS")%>'
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                            <asp:TemplateColumn>
                                                                <HeaderStyle HorizontalAlign="right"  CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="right"  VerticalAlign="Top" CssClass="grid-first-item">
                                                                </ItemStyle>
                                                                <HeaderTemplate>
                                                                    <asp:LinkButton ID="lphy" runat="server" Text='PhysicalAmt'  CausesValidation =false CommandArgument="ibphy"
                                                                        CommandName="TotalAmtPC" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibphy" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                        Visible="false" CommandArgument="ibphy" CommandName="TotalAmtPC" CausesValidation="False"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblphy" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "TotalAmtPC")%>'
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                            <asp:TemplateColumn>
                                                                <HeaderStyle HorizontalAlign="right"  CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="right"  VerticalAlign="Top" CssClass="grid-first-item">
                                                                </ItemStyle>
                                                                <HeaderTemplate>
                                                                    <font size="2">
                                                                        <asp:Label ID="lbldiff" CssClass="normalTextBigBold" Text="Difference" runat="server"></asp:Label></font>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="txtdiff" CssClass="normalTextsmallerBold" runat="server" ForeColor="red"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
							
																		
										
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
							<td  align =center valign=top colspan=3 >
							 <input  id="btnclose" type=button   value="Close" accesskey="c" onclick="javascript:window.close();"/>
							</td>
							</tr>
						</table>


    </form>
</body>
</html>
