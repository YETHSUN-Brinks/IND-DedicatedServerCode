
<%@ Page Language="vb" AutoEventWireup="false"  MasterPageFile="~/MPBASSMain.master" Inherits="BASS.ReassignRouteLock"  CodeFile="ReassignRouteLock.aspx.vb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Lock&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"></font> 
</asp:content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">


		<script language="javascript">
<!--
function validateForm()
{
  
   
  if (CheckCBLATM('cblshift',"Please Select atleast one Shift")== false )
		{
		return false ;
		}
   	
	if (CheckCBLATM('cblbranch',"Please Select atleast one Branch")== false )
			{
			return false ;
			}
	   	
	if (CheckCBLATM('cblroute',"Please Select atleast one Run No.")== false )
			{
			return false ;
			}
	   	
	if (CheckCBLATM('cblatm',"Please Select atleast one Atm ID")== false )
			{
			return false ;
			}

    var pvalue = document.all.checkprocess.value
	
   if (pvalue == "P")
	{	
		alert("Please wait first query in process");
		return false;
	}
	else
	{
		document.all.checkprocess.value = "P"
		document.all.lbsubmit.value =  "Query in process"
		return true ;
	}
	
}

//-->
		</script>
	
			
						<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="3"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="15%"><span class="normalTextSmallerBold">Run Date<font color="red"><b>*</b></font></span></td>
								<td vAlign="top" align="left"><asp:label id="lblrundate" Runat="server" CssClass="normalTextSmallerBold"></asp:label></td>
								<td></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="15%"><span class="normalTextSmallerBold">Shift <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee" width="75%"><asp:checkboxlist id="cblshift" Runat="server" CssClass="normalTextSmallerBold" RepeatColumns="5"
										AutoPostBack="True">
										<asp:ListItem Value="1">01</asp:ListItem>
										<asp:ListItem Value="2">02</asp:ListItem>
									</asp:checkboxlist></td>
								<td vAlign="top" align="left" bgColor="#eeeeee" width="10%">
									<asp:checkbox id="cbshift" Visible="True" onclick="javascript: return SelectAll (this.checked, this.id,'cblshift');"
										runat="server" CssClass="normalTextSmallerBold" ForeColor="#3366ff" Text="Select All"></asp:checkbox>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="15%">
									<asp:Label ID="lblbranch" CssClass="normalTextSmallerBold" text="Branch" Visible="False" Runat="server"></asp:Label>
								</td>
								<td vAlign="top" width="60%">
									<asp:checkboxlist id="cblbranch" Runat="server" CssClass="normalTextSmallerBold" RepeatColumns="5"
										AutoPostBack="True" DataTextField="cashbranchname" DataValueField="branchid"></asp:checkboxlist></td>
								<td vAlign="top" align="left" width="15%">
									<asp:checkbox id="CheckAll" Visible="False" onclick="javascript: return SelectAll (this.checked, this.id,'cblbranch');"
										runat="server" CssClass="normalTextSmallerBold" ForeColor="#3366ff" Text="Select All"></asp:checkbox>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="15%"><asp:label id="lblrun" Runat="server" CssClass="normalTextSmallerBold" text="Run No" Visible="False"></asp:label></td>
								<td vAlign="top" bgColor="#eeeeee">
									<div id="divroute" runat="server"><asp:checkboxlist id="cblroute" Runat="server" CssClass="normalTextSmallerBold" RepeatColumns="5"
											DataTextField="runno" DataValueField="routeid" AutoPostBack="True" Visible="False"></asp:checkboxlist></div>
											
											
								</td>
								<td vAlign="top" align="left" bgColor="#eeeeee" width="15%">
									<asp:checkbox id="cbroute" onclick="javascript: return SelectAll (this.checked, this.id,'cblroute');"
										runat="server" CssClass="normalTextSmallerBold" ForeColor="#3366ff" Text="Select All" Visible="False"></asp:checkbox>
								</td>
							</tr>
							<tr> 
								<td vAlign="top" align="left" width="15%"><asp:label id="lblatm" Runat="server" CssClass="normalTextSmallerBold" text="Atm Id" Visible=  "False"></asp:label></td>
								<td vAlign="top">
								
										<asp:DataList id="dlatm"   Width="100%"  CellSpacing="1" CellPadding="1" Visible="false" DataKeyField="atmid" 
											runat="server" ShowHeader= "True" ShowFooter="False" >
											<HeaderTemplate  >
											<table cellpadding=0 cellspacing=0 border=0  width="100%" >
												<tr>
												<td width="5%">
													
												</td>
												<td width="20%">
													<asp:Label ID="Label11" CssClass="normalTextSmallerBold" Runat="server" text="Atm Id">
													</asp:Label>	
												</td>
												<td width="30%">
													<asp:Label ID="Label12" CssClass="normalTextSmallerBold" Runat="server" text="Old Atm Officer">
													</asp:Label>	
												</td>
												<td width="25%">
													<asp:Label ID="Label13" CssClass="normalTextSmallerBold" Runat=server text="New Atm Officer.">
													</asp:Label>	
												</td>
												<td width="15%">
												    <asp:Label ID="lblhrlimit" CssClass="normalTextSmallerBold" Runat=server text="Hour Limit">
													</asp:Label>	
												</td>
											
												</tr>
											</table>
											
											
											</HeaderTemplate>
											<ItemTemplate>
											<table cellpadding=0 cellspacing=0 border=0  width="100%" >
												<tr>
													<td width="5%">
														<asp:Label ID="lblgan" Runat="server" Visible="false" text='<%# DataBinder.Eval(Container,"DataItem.atmid")%>'>
														</asp:Label>
														<asp:Label ID="lbllockid" Runat="server" Visible=  "false" text='<%# DataBinder.Eval(Container,"DataItem.locktypeid")%>'>
														</asp:Label>
														<asp:CheckBox ID="cbatm1" Runat="server"></asp:CheckBox>
													</td>
													
													<td width="20%">
														<asp:Label ID="lbgan" CssClass="normalTextSmaller" Runat=server text='<%#DataBinder.Eval(Container,"DataItem.atmnumber")%>' CommandName='select'>
														</asp:Label>
													</td>
													<td width="30%">
														<asp:Label ID="lbloldatmoffB" CssClass="normalTextSmaller" Runat=server text='<%#DataBinder.Eval(Container,"DataItem.oldatmoff")%>' CommandName='select'>
														</asp:Label>
													</td>
													<td width="25%">
														<asp:Label ID="lblnewatmoffB" CssClass="normalTextSmaller" Runat=server text='<%#DataBinder.Eval(Container,"DataItem.fname")%>' CommandName='select'>
														</asp:Label>
													</td>
													<td width="15%">
														<asp:Label ID="lblhrlimitB" CssClass="normalTextSmaller" Runat=server text='<%#DataBinder.Eval(Container,"DataItem.oper_hour_limit")%>' CommandName='select'>
														</asp:Label>
													</td>
												</tr>
												
											
											</table>
																								
											</ItemTemplate>
										</asp:DataList>
									
								</td>
								<td vAlign="top" align="left" width="15%">
									<asp:checkbox id="cbatm" onclick="javascript: return SelectAll (this.checked, this.id,'cbatm1');"
										runat="server" CssClass="normalTextSmallerBold" ForeColor="#3366ff" Text="Select All" Visible=  "False"></asp:checkbox>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="15%"><asp:label id="lblhrs" Visible="True" Runat="server" CssClass="normalTextSmallerBold" text="Hour Limit"></asp:label>
									<span class="normalTextSmallerBold"><font color="red"><b></b></font></span>
								</td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:DropDownList ID="ddlhrs" Width="75px" CssClass="fr2" Runat="server" Visible="True">
										<asp:ListItem Value="4">4</asp:ListItem>
										<asp:ListItem Value="8">8</asp:ListItem>
										<asp:ListItem Value="12">12</asp:ListItem>
										<asp:ListItem Value="24" Selected="True">24</asp:ListItem>
									</asp:DropDownList>
								</td>
								<td vAlign="top" align="left" bgColor="#eeeeee" width="15%">
								</td>
							</tr>
							<tr>
								<td>&nbsp;</td>
								<td>&nbsp;</td>
							</tr>
							<tr>
								<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" DisplayMode="BulletList"
										HeaderText="We have found following Errors" ShowSummary="True" EnableClientScript="True"></asp:validationsummary></td>
							</tr>
							<tr>
								<td width="100%" colSpan="2">
									<table cellSpacing="2" cellPadding="3" width="100%" border="0">
										<tr>
											<td width="15%"></td>
											<td vAlign="top" align="left" width="20%"><input id="lbsubmit" accessKey="s" type="submit" onClick="return validateForm()" value="Open Lock"
													name="lbsubmit" runat="server">
											</td>
											<td vAlign="top" align="left" width="10%"><input accessKey="c" type="button" onclick="cancelme('../default.aspx')" value="Cancel">
											</td>
											<td width="45%"></td>
										</tr>
									</table>
								</td>
							</tr>
							<tr>
								<td class="normalTextSmaller" align="center" colSpan="2"><asp:label id="lblmessage" Runat="server" EnableViewState="False"></asp:label></td>
							</tr>
							<tr>
														
								<td vAlign="top" colSpan="2">
									<table >
										<tr>
											<td  valign= top align=left>
												<span class="normalTextSmaller"><font color="red"><b>*</b></font>
												are required fields</span>&nbsp;
											
												<asp:label id="lblquery" Runat="server" Visible="False"></asp:label>
												<asp:label id="lblmsg" Runat="server" Font-Bold="True" ForeColor="#ff0033"></asp:label>&nbsp;
												<input id="checkprocess" runat="server" type="hidden" NAME="checkprocess">
											
											</td>
											<td  valign=top  align=left>
												<DIV ID="divmh" STYLE="
													WIDTH:15px; 
													HEIGHT:15px; 
													BACKGROUND-COLOR:Brown; 
													layer-background-color:red">
												</DIV>&nbsp;
											</td>
												
											<td  valign= top align=left>
													<span class="normalTextSmaller">MH Lock</span>
											</td>
											<td  valign=center align=left>
												<DIV ID="divsng" STYLE="
													WIDTH:15px; 
													HEIGHT:15px; 
													BACKGROUND-COLOR:Blue; 
													layer-background-color:red">
												</DIV>&nbsp;
											</td>
												
											<td  valign= top align=left>
													<span class="normalTextSmaller">S & G Lock</span>
											</td>
											
											
											</tr>
										</table>
								</td>
								
							</tr>
							<tr>
								<td>&nbsp;</td>
								<td colspan="2">
									<div id="lkstatus" runat="server">
										<table border="0" cellpadding="1" cellspacing="1" width="100%">
											<tr>
												<td colspan="4" bgcolor="#117fc0">
													<asp:Label Runat="server" text="Lock Generation Result" CssClass="normaltextsmallerbold" ForeColor="White"
														ID="Label1"></asp:Label>
												</td>
											</tr>
											<tr bgcolor="#eeeeee">
												<td>
													<asp:Label Runat="server" text="Lock Name" CssClass="normaltextsmallerbold" ID="Label2"></asp:Label>
												</td>
												<td>
													<asp:Label Runat="server" text="Sent To Process" CssClass="normaltextsmallerbold" ID="Label3"></asp:Label>
												</td>
												<td>
													<asp:Label Runat="server" text="Get Combination" CssClass="normaltextsmallerbold" ID="Label4"></asp:Label>
												</td>
												<td>
													<asp:Label Runat="server" text="Error In Lock" CssClass="normaltextsmallerbold" ID="Label5"></asp:Label>
												</td>
											</tr>
											<tr>
												<td>
													<asp:Label Runat="server" text="SNG" CssClass="normaltextsmaller" ID="Label6"></asp:Label>
												</td>
												<td>
													<asp:Label Runat="server" CssClass="normaltextsmaller" id="lblsgsend"></asp:Label>
												</td>
												<td>
													<asp:Label Runat="server" CssClass="normaltextsmaller" id="lblsgopen"></asp:Label>
												</td>
												<td>
													<asp:Label Runat="server" CssClass="normaltextsmaller" id="lblsgerror" ForeColor="RED"></asp:Label>
												</td>
											</tr>
											<tr bgcolor="#eeeeee">
												<td>
													<asp:Label Runat="server" text="MH" CssClass="normaltextsmaller" ID="Label7"></asp:Label>
												</td>
												<td>
													<asp:Label Runat="server" CssClass="normaltextsmaller" ID="lblcenconsend"></asp:Label>
												</td>
												<td>
													<asp:Label Runat="server" CssClass="normaltextsmaller" ID="lblcenconopen"></asp:Label>
												</td>
												<td>
													<asp:Label Runat="server" CssClass="normaltextsmaller" ID="lblcenconerror" ForeColor="RED"></asp:Label>
												</td>
											</tr>
										</table>
									</div>
								</td>
							</tr>
						</table>
					
		</asp:content>
