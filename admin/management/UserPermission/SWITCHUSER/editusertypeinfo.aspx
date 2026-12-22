<%@ Page Language="vb" AutoEventWireup="false" Inherits="admin.editusertypeinfo" MasterPageFile ="~/MPadminMain.master" CodeFile="editusertypeinfo.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="/../../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Security&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Edit User Allocation 
											
											</font></font></asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">
<script language =javascript >
 function checkall()
			{
			alert(1);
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
</script>

<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
							
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2" style="HEIGHT: 10px"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td valign="top" align="left" width="25%"><span class="normalTextsmallerBold">Switch<font color="red"><b>*</b></font></span></td>   
								<td valign="top">
								<asp:DropDownList ID="ddlswitch" Runat="server" DataTextField="networkname" DataValueField="networkid"
													AutoPostBack="True"></asp:DropDownList><asp:RequiredFieldValidator ID="rfvnetw" EnableClientScript="True" ControlToValidate="ddlswitch" CssClass="normalTextSmallerBold"
													Display="Dynamic" ErrorMessage="Please Select Switch" Runat="server"></asp:RequiredFieldValidator><asp:RangeValidator ID="rvswitch" MaximumValue="99" MinimumValue="1" ControlToValidate="ddlswitch" CssClass="normalTextSmallerBold"
													Display="Dynamic" ErrorMessage="Please Select Switch" Runat="server"></asp:RangeValidator>
													<asp:Label ID=lblswitch runat =server CssClass=normalTextBigBold ></asp:Label> 
								</td> 
							</tr>
							<tr>
								<td valign="top" align="left" width="25%"><span class="normalTextsmallerBold">Employee Name<font color="red"><b>*</b></font></span></td>   
								<td valign="top" bgcolor="#eeeeee"><asp:DropDownList ID="ddlemp" Runat="server" CssClass="fr2" DataTextField="networkempname" DataValueField="networkempid"></asp:DropDownList>&nbsp;&nbsp;
								
							
								<asp:RangeValidator ID="Rangevalidator1" Runat ="server" CssClass="normalTextSmallerBold" MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlemp" ErrorMessage="Please Select Employee" Type=Integer></asp:RangeValidator></td> 
							</tr>
							<tr>
											<td width="20%" class="normalTextSmallerBold" valign="top">Customer<font color="red"><b>*</b></font></td>
											<td ><asp:CheckBox ID="cbpresent" OnClick="return SelectAll (this.checked, this.id,'cblcust');" Runat="server"
													Text="Select All" CssClass="normalTextSmallerbold"></asp:CheckBox><asp:CheckBoxList ID="cblcust" Runat="server" CssClass="normalTextSmallerBold" DataTextField="customername"
													DataValueField="customerid" RepeatColumns="3" RepeatDirection="Horizontal"></asp:CheckBoxList></td>
										</tr>
							
							
							<tr>
								<td valign="top" align="left" width="25%"><span class="normalTextSmallerBold">Group<font color="red"><b>*</b></font></span></td>    
								<td valign="top" bgcolor="#eeeeee" ><asp:DropDownList ID="ddlgroup" Runat="server" CssClass="fr2" DataTextField="groupname" DataValueField="groupid"></asp:DropDownList>&nbsp;&nbsp;
								<A href="javascript:GetUrl('../../../management/UserPermission/group/editGroup.aspx?flg=3&amp;su=')">
							<IMG alt="Add New Group" src="../../../images/new.gif" border="0"></A>
								<asp:RangeValidator ID="rvgroup" Runat ="server" CssClass="normalTextSmallerBold" MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlgroup" ErrorMessage="Please Select Group" Type=Integer></asp:RangeValidator></td>  
							</tr>
							
														
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Login Name<font color="red"><b>*</b></font></span></td>
								<td valign="top">									
									
									<asp:TextBox ID="txtuser" Runat="server" CssClass="fr2"></asp:TextBox><asp:RequiredFieldValidator ID="Requiredfieldvalidator1" Runat="server" EnableClientScript="True" Display="Dynamic" CssClass="normalTextSmallerBold"  ErrorMessage="Please enter the user name" ControlToValidate="txtuser"></asp:RequiredFieldValidator>
								</td>
							</tr>							
							
							
							<tr>
								
								    <td valign="top" align="left" width="25%"><span class="normalTextSmallerBold"><asp:label ID="lblpwd" text="Password" Runat="server"></asp:label><font color="red"><b>*</b></font></span></td> 
								    
								<td valign="top" bgcolor="#eeeeee"><asp:TextBox ID="txtpwd" Runat="server" CssClass="fr2" visible=True TextMode="Password"></asp:TextBox><asp:RequiredFieldValidator ID="rfvpwd" Runat="server" EnableClientScript="True" Display="Dynamic" CssClass="normalTextSmallerBold"  ErrorMessage="Please enter the password" ControlToValidate="txtpwd"></asp:RequiredFieldValidator></td> 								
							</tr>																						
							<tr>
								<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" EnableClientScript="True"
										DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"></asp:validationsummary></td>
							</tr>
							<tr>
								<td colSpan="2"><font color="red"><asp:Label id="lblErrMsgVendor" Visible="False" CssClass="normalTextSmaller" runat="server"
											text="Please select Vendor Name"></asp:Label></font></td>
							</tr>							
							<tr>
								<td colSpan="2"><font color="red"><asp:Label id="lblErrMsgProduct" Visible="False" CssClass="normalTextSmaller" runat="server"
											text="Please select Product Name"></asp:Label></font></td>
							</tr>
							<tr>
								<td width="100%" colSpan="2">
									<table cellSpacing="2" cellPadding="3" width="100%" border="0">
										<tr>
											<td width="22%">&nbsp;</td>
											<td vAlign="top" align="right" width="10%"><input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server" OnClick="return checkall();" />
											</td >
											 <td valign="top" align="left" width="15%"><input type=submit value="Submit &amp; Exit" id=lbSave runat =server /></td>
											<td vAlign="top" align="left" width="10%"><input id="btnclose" runat=server  accessKey="c" type="button" value="Cancel">
											
											</td>
											<td>&nbsp;</td>
										</tr>
									</table>
								</td>
							</tr>
							<tr>
								<td class="normalTextSmaller" align="center" colSpan="2"><asp:label id="lblmessage" Runat="server" EnableViewState="False"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" colSpan="2" height="215"><span class="normalTextSmaller"><font color="red"><b>*</b></font>
										are required fields</span>&nbsp;</td>
							</tr>
						</table>
					
</asp:Content>