<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.parameters" MasterPageFile ="~/MPBASSMain.master" CodeFile="parameters.aspx.vb" %>

<asp:Content ID="Content1"  runat="server" ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Options&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Parameters</font>
</asp:Content>
<asp:Content ID="Content2"  runat="server" ContentPlaceHolderID="CPH2">
<script language ="javascript" type="text/javascript" >

function cpday10(pvalue){
	var frmv=document.getElementById("ctl00_CPH2_dgparameters_ctl14_txtvalue");	
	var frmpv=document.getElementById(pvalue);	

	
	if (parseInt(frmpv.value) > parseInt(frmv.value) )
	    
	    {
	    alert('Change password days should be less then Unique Password Duration')
	    return false
	    }	    
	    else
	    {
	        if (Page_ClientValidate()== true)
		        {
			        return true;
		        }
			        else
		        {
			        return false;
		        }
	    
	    }	    
	}
	
	
function cpday11(pvalue){
	var frmv=document.getElementById("ctl00_CPH2_dgparameters_ctl03_txtvalue");	
	var frmpv=document.getElementById(pvalue);

	
	if (parseInt(frmpv.value) > parseInt(frmv.value) )
	    
	    {
	    alert('Remind Password  should be less then Change Password' )
	    return false
	    }	    
	    else
	    {
	        if (Page_ClientValidate()== true)
		        {
			        return true;
		        }
			        else
		        {
			        return false;
		        }
	    
	    }	    
	}
	
	function cpday12(pvalue){
	var frmv=document.getElementById("ctl00_CPH2_dgparameters_ctl03_txtvalue");	
	var frmpv=document.getElementById(pvalue);
	
	
	if (parseInt(frmpv.value) < parseInt(frmv.value) )
	    
	    {
	    alert('Unique Password Duration should be greather then Change password days ')
	    return false
	    }	    
	    else
	    {
	        if (Page_ClientValidate()== true)
		        {
			        return true;
		        }
			        else
		        {
			        return false;
		        }
	    
	    }	    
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
											<td>										  
											</td>
										</tr>
										<tr>
											<td>										  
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
									<asp:DataGrid ID="dgparameters" Runat="server" Width="100%"  DataKeyField="code" HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Left" width="5%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="5%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbcode" Runat="server" text='Code' CommandArgument="ibcode" CommandName="code"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibcode" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible="false" CommandArgument="ibcode" CausesValidation=False CommandName="code" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblcode" CssClass="normalTextSmaller" runat="server" text='<%# DataBinder.Eval(Container, "DataItem.code")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Left" width="30%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="30%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbparameters" Runat="server" text='Parameters' CommandArgument="ibparameters" CommandName="param"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibparameters" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible="false" CommandArgument="ibparameters" CausesValidation=False CommandName="param" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label7" CssClass="normalTextSmaller" runat="server" text='<%# DataBinder.Eval(Container, "DataItem.param")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>
												
											<asp:templatecolumn>
												<headerstyle horizontalalign="Left" width="5%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle width="5%" cssclass="grid-item"></itemstyle>
												<HeaderTemplate>
													<asp:Label ID="lbloption" Runat="server" >Option</asp:Label>
												</HeaderTemplate>
												<itemtemplate>
													<asp:CheckBox ID="cbstatus" Runat="server" Checked='<%#DataBinder.Eval(Container, "DataItem.status")%>'></asp:CheckBox>
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Left" width="10%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle width="10%" cssclass="grid-item"></itemstyle>
												<HeaderTemplate>
													<asp:Label ID="lblvalue" Runat="server">Value</asp:Label>
												</HeaderTemplate>
												<itemtemplate>												
													<asp:TextBox ID="txtvalue" Runat="server" Width="50%" Text='<%#DataBinder.Eval(Container, "DataItem.pvalue")%>' Visible="false"></asp:TextBox>
													 <asp:RangeValidator ID="rvland" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                                    ErrorMessage="Please Enter Days" ControlToValidate="txtvalue" Type="Integer"
                                                    MinimumValue="1" MaximumValue="3000" EnableClientScript="True"></asp:RangeValidator>
                                                     <asp:RequiredFieldValidator  ID="rfvid" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter Days"
                                                    ControlToValidate="txtvalue"></asp:RequiredFieldValidator>
               
                                                    
												</itemtemplate>
											</asp:templatecolumn>
														
											<asp:templatecolumn>
												<headerstyle horizontalalign="Left" width="20%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle width="20%" cssclass="grid-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbUpdate" Runat="server" text='Update'></asp:LinkButton>
													<asp:ImageButton ID="ibUpdate" Runat="server" Visible="False" AlternateText="Sort" ImageUrl="../../../images/up.gif" CausesValidation="False"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Button ID="btnUpdate" Visible='<%#Session("IsEditAllowed")%>' CssClass="normalTextSmaller" Text='&nbsp;Update' Runat="server" CommandName="Update"></asp:Button>
													<!--<asp:Button ID="btnAdd" CssClass="normalTextSmaller" Text='&nbsp;Add' Runat="server" CommandName="Edit"></asp:Button>-->
												</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Left" width="30%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle width="30%" cssclass="grid-item"></itemstyle>
												<HeaderTemplate>
													<asp:label ID="lblmessageHEADER" Runat="server" text='Message'></asp:label>													
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblmessage" Runat="server" text=''></asp:label>
												</itemtemplate>
											</asp:templatecolumn>
																					
									</Columns>
									</asp:DataGrid>
									
								</td>
							</tr>
							
							<tr><td valign="top" colspan="2" width="100%"><BA:PagePosition id="PagePosition" visible="True" runat="server" /></td></tr>							
						</table>
		</asp:Content> 			