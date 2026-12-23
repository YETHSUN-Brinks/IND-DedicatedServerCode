<%@ Reference Page="~/ErrMessage.aspx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.UserAllocation"  MasterPageFile ="~/MPBASSMain.master" CodeFile="UserAllocation.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="/../../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Security&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;User Allocation 
											</font></font>
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">


		<script language="javascript">
		 function checkall()
			{
			if (Page_ClientValidate() == true){		
					var checkbox_choice=false;
		   				for(i=0;i<document.all.status.value;i++)
						{
							if(eval("document.all.cbluser_"+i+".checked"))				
									checkbox_choice=true;				
						}
						if (!checkbox_choice){
							alert("Please Select User");
							return false;
						}				
						
						return true;
					}
					else{
						return false;
					} 	
			
			}
		
		
		</script>
		<table cellpadding="1" cellspacing="1" class="tan-border" width="100%" border="0" height="500">
							<tr>
								<td valign="top">
									<table cellSpacing="0" cellPadding="0" width="100%" border="0">
										<tr>
											<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server" text='User Allocation'></asp:label></td>
										</tr>
										<tr>
											<td width="20%" class="normalTextSmallerBold">Switch<font color="red"><b>*</b></font></td>
											<td><asp:DropDownList ID="ddlswitch" Runat="server" DataTextField="networkname" DataValueField="networkid"
													AutoPostBack="True"></asp:DropDownList><asp:RequiredFieldValidator ID="rfvnetw" EnableClientScript="True" ControlToValidate="ddlswitch" CssClass="normalTextSmallerBold"
													Display="Dynamic" ErrorMessage="Please Select Switch" Runat="server"></asp:RequiredFieldValidator><asp:RangeValidator ID="rvswitch" MaximumValue="99" MinimumValue="1" ControlToValidate="ddlswitch" CssClass="normalTextSmallerBold"
													Display="Dynamic" ErrorMessage="Please Select Switch" Runat="server"></asp:RangeValidator></td>
										</tr>
										<tr>
											<td>&nbsp;</td>
										</tr>
										<tr>
											<td width="20%" class="normalTextSmallerBold" valign="top">User<font color="red"><b>*</b></font></td>
											<td bgcolor="#eeeeee"><asp:CheckBoxList ID="cbluser" Runat="server" CssClass="normalTextSmallerBold" DataTextField="username"
													DataValueField="userid" RepeatColumns="3" RepeatDirection="Horizontal"></asp:CheckBoxList></td>
										</tr>
										<tr>
											<td>&nbsp;</td>
										</tr>
										<tr>
											<td>&nbsp;</td>
										</tr>
										<tr>
											<td class="normalTextSmaller" align="center" colSpan="2"><asp:label id="lblmessage" Runat="server" EnableViewState="False"></asp:label></td>
										</tr>
										<tr>
											<td width="20%" class="normalTextSmallerBold"></td>
											<td><input id="bsubmit" name="Submit" value="Submit" type="submit" runat="server" OnClick="return checkall();"><input type="hidden" runat="server" id="status" NAME="status">
											&nbsp;&nbsp;
										</tr>
										<tr height="8">
											<td>&nbsp;</td>
										</tr>
										<asp:Panel ID="panuser" Runat="server" Visible="False">
											<tr>
												<td width="20%" class="normalTextSmallerBold" valign="top" colspan="2">Assigned 
													User</td>
											</tr>
											<tr height="8">
												<td>&nbsp;</td>
											</tr>
											<tr>
												<td vAlign="top" bgColor="#000000" colSpan="2" height="1"><IMG height="1" src="<%=Application("APPLICATION_PATH")%>/Images/0x0.gif" border="0"></td>
											</tr>
											<tr>
												<td colspan="2">
													<asp:DataList ID="dluser" CellPadding="2" CellSpacing="0" Runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee" DataKeyField="clsid">
														<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
														<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
														<HeaderTemplate>
															<table cellpadding="1" cellspacing="1" border="0" width="100%">
																<tr>
																<td width="10%" valign=top></td>
																	<td class="normalTextSmaller" align="left" width="15%"><asp:LinkButton ID="lbswitchname" Runat="server" text='Switch Name' ></asp:LinkButton></td>
																	<td class="normalTextSmaller" align="left" width="40%"><asp:LinkButton ID="lbuser" Runat="server" text='User Name'></asp:LinkButton></td>
																</tr>
																
															</table>
														</HeaderTemplate>
														<ItemTemplate>
															<table cellpadding="1" cellspacing="1" border="0" width="100%">
																<tr>
																<td class="normalTextSmaller" align="left" width="10%"><asp:ImageButton ID="cmddel"  Runat="server"  ImageUrl="../../../images/icon-delete.gif"  EnableViewState=False  AlternateText="Delete" CommandName="Delete" CausesValidation=False>
																	</asp:ImageButton></td>
																	<td class="normalTextSmaller" align="left" width="15%"><%# DataBinder.Eval(Container.DataItem,"networkname")%></td>
																	<td class="normalTextSmaller" align="left" width="40%"><%# DataBinder.Eval(Container.DataItem,"username")%></td>
																</tr>
															</table>
														</ItemTemplate>
													</asp:DataList>
												</td>
											</tr>
										</asp:Panel>
									</table>
								</td>
							</tr>
						</table>
				
			
</asp:Content>