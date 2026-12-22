<%@ Reference Page="~/ErrMessage.aspx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="Admin.securityPermission" MasterPageFile ="~/MPAdminMain.master" CodeFile="securityPermission.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0">
<font face="arial" size="1">&nbsp;<A title="Home" href="/../../default.aspx">Home</A>
</font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0">
<font face="arial" size="1">&nbsp;Security&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0">
&nbsp;Customer&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0">
<font face="arial" size="1">&nbsp;Allocation </font></font>
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">



		<script language="javascript">
		
		
		function checkcblist()
{

var frm = document.forms[0];
				var vCount = 0;
				for (i=0; i<frm.length; i++){
					if (frm.elements[i].name.indexOf('cblcust_') != -1){
							if(frm.elements[i].checked == true) {
									vCount++;
								}
						} 
					}
					
				if (vCount==0)
				{	
					alert('Please Select atleast One Customer')
					return false;
				}
					else
				{
					return true;
				}
				}
				
				
		 function checkall()
			{
			if (Page_ClientValidate() == true){		
					var checkbox_choice=false;
		   				for(i=0;i<document.all.status.value;i++)
						{
							if(eval("document.all.cblcust_"+i+".checked"))				
									checkbox_choice=true;				
						}
						if (!checkbox_choice){
							alert("Please Select Customer");
							return false;
						}				
						
						return true;
					}
					else{
						return false;
					} 	
			
					
			}
		
		 function SelectAll(chkVal, idVal,conName) 
			{
				var conlength = conName.length;
				var frm = document.forms[0];
				if (idVal.indexOf('conName') != -1 && chkVal == true)
					  alert(5);
						for (i=0; i<frm.length; i++) {
								if (idVal.indexOf (idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {
										if(chkVal == true) {
											frm.elements[i].checked = true; 
										 } 
										else  {
											frm.elements[i].checked = false; 
										}
									 } 
							} 
	   	   	} 
		</script>
	
						<table cellpadding="0" cellspacing="0" class="tan-border" width="100%" border="0" >
						    <tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>
							<tr>
							<td colspan="3" class="tableHeaderText" align="left" bgColor="#117fc0"><asp:label id="lbltitle" Runat="server">Customer Allocation</asp:label></td>
								</tr>
							<tr>
								<td valign="top">
									<table cellSpacing="0" cellPadding="0" width="100%" border="0">
										<tr>
											<td width="20%" class="normalTextSmallerBold">Switch<font color="red"><b>*</b></font></td>
											<td><asp:DropDownList ID="ddlswitch" Runat="server" DataTextField="unamentcode" DataValueField="userid"
													AutoPostBack="true"></asp:DropDownList><asp:RequiredFieldValidator ID="rfvnetw" EnableClientScript="True" ControlToValidate="ddlswitch" CssClass="normalTextSmallerBold"
													Display="Dynamic" ErrorMessage="Please Select Switch" Runat="server"></asp:RequiredFieldValidator>
													<asp:RangeValidator ID="rvswitch" MaximumValue="99" MinimumValue="1" ControlToValidate="ddlswitch" CssClass="normalTextSmallerBold"
													Display="Dynamic" ErrorMessage="Please Select Switch" Runat="server"></asp:RangeValidator></td>
										</tr>
										<tr>
											<td>&nbsp;</td>
										</tr>
										
										<tr>
											<td width="20%" class="normalTextSmallerBold" valign="top">Customer<font color="red"><b>*</b></font></td>
											<td bgcolor="#eeeeee"><asp:CheckBox ID="cbpresent" OnClick="return SelectAll (this.checked, this.id,'cblcust');" Runat="server"
													Text="Select All" CssClass="normalTextSmallerbold"></asp:CheckBox><asp:CheckBoxList ID="cblcust" Runat="server" CssClass="normalTextSmallerBold" DataTextField="customername"
													DataValueField="customerid" RepeatColumns="3" RepeatDirection="Horizontal"></asp:CheckBoxList></td>
										</tr>
										<tr>
											<td>&nbsp;</td>
										</tr>
										<tr>
											<td class="normalTextSmaller" align="center" colSpan="2"><asp:label id="lblmessage" Runat="server" EnableViewState="False"></asp:label></td>
										</tr>
										<tr>
											<td width="20%" class="normalTextSmallerBold"></td>
											<td><input id="bsubmit" name="Submit" value="Submit" type="submit" runat="server" OnClick="return checkall();"><input type="hidden" runat="server" id="status" NAME="status">&nbsp;&nbsp;<input type="button" name="hlcancel" id="hlcancel" value="Cancel" onclick="cancelme('CustomerList.aspx');"></td>
										</tr>
									</table>
								</td>
							</tr>
						</table>
					</asp:Content>