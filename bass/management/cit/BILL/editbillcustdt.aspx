<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editbillcustdt"  MasterPageFile ="~/MPBASSMain.master" CodeFile="editbillcustdt.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Billing Customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Ser Cust Allocatn</font> 
                								
								
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">


		<script language="javascript">
		function checkall(){
		//alert(document.all.countrouter.value)
			if(document.all.chkbillall.checked == true){
			//alert(document.all.countrouter.value)					
				for(i=0; i<document.all.countsrcudt.value; i++){
					eval("document.all.chksrcust_"+i+".checked=true;")
				}	
			}
			else{
				for(i=0; i<document.all.countsrcudt.value; i++){
					eval("document.all.chksrcust_"+i+".checked=false;")
				}	
			}
		}
		function Validall(){
			if(document.all.ddlbillcust.value == "0"){
				alert("Please Select Billing Customer")
				document.all.ddlbillcust.focus();
				return false;
			}
			var checkbox_choice = false;	
			for(i=0; i<document.all.countsrcudt.value; i++){				
				if(eval("document.all.chksrcust_"+i+".checked")){					
					checkbox_choice =true;
				}
			}	
			if(Massage(checkbox_choice," Service Customer")==false){
					return false;
				}								
			return true;
		}
		
		function Massage(a,msg){
			if (!a){
				alert("Please Select " + msg);
				return false;
			}
			return true;
		}
		</script>
	<table class="tan-border" cellSpacing="1" height="100" cellPadding="1" width="100%" border="0">
							
								<tr>
									<td colspan="3" class="tableHeaderText" align="left" bgColor="#117fc0"><asp:label id="lbltitle" Runat="server">You are adding Billing Customer Detail Information</asp:label></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Billing 
											Customer Name <font color="red"><b>*</b></font></span>
									</td>
									<td vAlign="top" bgColor="#eeeeee" colspan="2">
										<asp:DropDownList Runat="server" ID="ddlbillcust" DataValueField="billtocustomerid" DataTextField="billtocustomer"
											AutoPostBack="True"></asp:DropDownList>
										<asp:RangeValidator ID="Rangevalidator1" ControlToValidate="ddlbillcust" Runat="server" CssClass="normalTextSmaller"
											Display="Dynamic" ErrorMessage="Please Select Bill To Customer Name" MaximumValue="99999" Type=Integer MinimumValue="1"></asp:RangeValidator>
									</td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Service 
											Customer <font color="red"><b>*</b></font></span>
									</td>
									<td vAlign="top" width="60%" colSpan="1" rowSpan="1">
										<asp:CheckBoxList Runat="server" DataTextField="customername" DataValueField="customerid" RepeatDirection="Horizontal"
											RepeatColumns="4" ID="chksrcust" CssClass="normalTextSmallerBold"></asp:CheckBoxList>
											<input type="hidden" id="countsrcudt" runat=server>
									</td>
									<td valign="top"><asp:CheckBox Runat="server" onClick="checkall();" ID="chkbillall" CssClass="normalTextSmallerBold" Text="Select All"
											Visible="False"></asp:CheckBox></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Modified By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Modified On </asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
									<td vAlign="top"><asp:textbox id="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
								</tr>
								<tr>
									<td colSpan="3"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" DisplayMode="BulletList"
											HeaderText="We have found following Errors" ShowSummary="True" EnableClientScript="True"></asp:validationsummary></td>
								</tr>
								<tr>
									<td colSpan="2"><font color="red"><asp:label id="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" text="Please select Vendor Name"
												Visible="False"></asp:label></font></td>
								</tr>
								<tr>
									<td colSpan="2"><font color="red"><asp:label id="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" text="Please select Product Name"
												Visible="False"></asp:label></font></td>
								</tr>
								<tr>
									<td width="100%" colSpan="2">
										<table cellSpacing="2" cellPadding="3" width="100%" border="0">
											<tr>
												<td width="26.9%">&nbsp;</td>
												<td vAlign="top" align="right" width="10%"><input id="lbsubmit" accessKey="s" type="submit" value="Submit"  name="lbsubmit" runat="server">
												</td>
												<td vAlign="top" align="right" width="10%"><input id="lbSave" accessKey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
														runat="server">
												<td vAlign="top" align="left" width="10%"><input id="btnclose" accessKey="c" runat="server" type="button" value="Cancel" NAME="btnclose"></td>
												<td width="43%" colSpan="1">&nbsp;</td>
											</tr>
										</table>
									</td>
								</tr>
								<tr>
									<td class="normalTextSmaller" align="center" colSpan="2"><asp:label id="lblmessage" Runat="server" EnableViewState="False"></asp:label></td>
								</tr>
								<tr>
									<td vAlign="top" colSpan="2"><span class="normalTextSmaller"><font color="red"><b>*</b></font>
											are required fields</span>&nbsp;</td>
								</tr>
								<tr>
									<td vAlign="top" align="center" colSpan="2"><!--#Include virtual="../../../includes/hotkeyedit.inc"--></td>
								</tr>
							</table>
					</asp:Content>

