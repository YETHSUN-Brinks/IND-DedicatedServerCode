<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RemovePickup.aspx.vb" MasterPageFile="~/MPBASSMain.master" Inherits="BASS.RemovePickup" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="STOP" Src="~/UserControls/StopEntry.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="../Images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;E-CDP
            <img alt="" hspace="0" src="../images/arrow1.gif"
                border="0">&nbsp;Add Random Pickup&nbsp;</font> 
            
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
 
    
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>
													
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
											<td class="smlheading" valign="top" width="30%">Branch Name</td>
											<td class="smlheading" valign="top" width="30%">Service Customer</td>
											<td class="smlheading" valign="top" width="15%">Batch Name</td>
											
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											<td valign="top">
											 <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2"  Width =90% DataTextField="branchname"
                                                        DataValueField="branchid" AutoPostBack="true">
                                                    </asp:DropDownList>  <asp:RangeValidator ID="RangeValidator2" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Branch" ControlToValidate="ddlbranch"
                    Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
											</td> 
											<td valign="top">
											  <asp:DropDownList ID="ddlcustname" runat="server" CssClass="fr2" Width =90%  DataTextField="customername"
                                                        DataValueField="customerid">
                                                    </asp:DropDownList>
                                                    
											</td>
											<td valign="top">
											<asp:DropDownList ID=ddlbatch  runat =server CssClass="fr2"  Width =90% DataTextField="batchnumber"
                                                        DataValueField="batchnumber">
                                                      
											
											</asp:DropDownList>  <asp:RangeValidator ID="rv45" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Batch" ControlToValidate="ddlbatch"
                    Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
											
											</td> 
											
											
											
											
											<td>
												<asp:ImageButton Runat=server ID="ibsearch"  ImageUrl="../images/search1.gif" AlternateText="Search" AccessKey ="s"></asp:ImageButton>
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
            <td height="300" valign="top" colspan="2" bgcolor="#ffffff">
                <asp:DataGrid ID="dgcdp" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True" DataKeyField ="cdpid">
                    <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                           <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Center" Width="20px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle CssClass="grid-edit-column" Width="20px"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="CheckAll" OnClick="javascript: return SelectAll(this.checked, this.id,'cbatm');"
                                        runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="cbatm" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn Visible="true">
                                <HeaderStyle HorizontalAlign="Center" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbcust" runat="server" Text='Customer' CommandArgument="ibcust"
                                        CommandName="customername" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibcust" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbcust" CausesValidation="False" CommandName="customername"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label4" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Center" Width="75px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="75px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbatmid" runat="server" Text='Stop ID' CommandArgument="ibatmid"
                                        CommandName="stopdesc" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibatmid" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbatmid" CausesValidation="False" CommandName="stopdesc"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblatmid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stopdesc")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Center" Width="150px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="150px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbaddress" runat="server" Text='BAIPL Stop' CommandArgument="ibaddress"
                                        CommandName="baiplid" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibaddress" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbaddress" CausesValidation="False" CommandName="baiplid"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label2" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.baiplid")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Center" Width="30px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="30px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbroute" runat="server" Text='A/C No' CommandArgument="ibroute"
                                        CommandName="accountno" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibroute" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbroute" CausesValidation="False" CommandName="accountno"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label3" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.accountno")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn >
                                <HeaderStyle HorizontalAlign="Center" Width="60px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="60px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbloc" runat="server" Text='HierarchyC' CommandArgument="ibloc"
                                        CommandName="hierarchycode" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibloc" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbloc" CausesValidation="False" CommandName="hierarchycode"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.hierarchycode")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn >
                                <HeaderStyle HorizontalAlign="Center" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbcash" runat="server" Text='PickupDate' CommandArgument="ibcash"
                                        CommandName="pickupdate" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibcash" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbcash" CausesValidation="False" CommandName="pickupdate"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblcash" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.pickupdate")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                           
                        </Columns>
                </asp:DataGrid>
                
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="ValidationSummary1" CssClass="normalTextSmaller" runat="server"
                    DisplayMode="BulletList" EnableClientScript="True" HeaderText="We have found following Errors."
                    ShowSummary="True"></asp:ValidationSummary>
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
							<td  align =center valign=top colspan=5>
							
							<input type=submit  id="btnsubmit" runat=server value="Remove All From Batch" />
							 <input  id="btnclose" type=button   value="Close" accesskey="c" onclick="cancelme('../default.aspx')"/>
							</td>
							</tr>
							 <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        
						</table>

   </asp:Content> 