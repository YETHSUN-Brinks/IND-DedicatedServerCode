<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.atmLevel" CodeFile="atmLevel.aspx.vb"  MasterPageFile="~/MPBASSMain.master"%>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID=CPH1 runat=server ID="c1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Machine/Stop
                &nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Stop Grp. Allocation&nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Grp. Allocation</font> 
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" runat="server" ID="Content1">
<script language="javascript">
			
		function getvalidate()
{
	var flag=false;
	var frmv=document.getElementById("dglevel");	
	sel=frmv.getElementsByTagName("SELECT");
	for(var i=0;i<sel.length;i++)
	{
		for(var j=i+1;j<sel.length;j++)
		{
			
			if(sel[i].value==sel[j].value)
			{
				flag=true;
				break;
				return false;
			}
		}
		if(flag){
			break;
			return true;
			}
	}
	if(flag){
		alert("Please Select Unique value");
		return false;
		}
		
	else{
		
		return true;
		}
		
	
}
                
				
					         
					      		        
						
		        
			        
			
	</script>
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList runat="server" ID="ddlbranch" AutoPostBack="True" DataTextField="branchname"
                    DataValueField="branchid">
                </asp:DropDownList>
                <asp:RequiredFieldValidator runat="server" Display="Dynamic" ErrorMessage="Please select Branch"
                    ControlToValidate="ddlbranch" InitialValue="0" CssClass="normaltextsmaller" ID="RequiredFieldValidator1"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Customer <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList AutoPostBack="True" runat="server" ID="ddlcustomer" DataValueField="customerid"
                    DataTextField="customername">
                </asp:DropDownList>
                <asp:RequiredFieldValidator Display="Dynamic" runat="server" ErrorMessage="Please select Customer"
                    ControlToValidate="ddlcustomer" InitialValue="0" CssClass="normaltextsmaller"
                    ID="RequiredFieldValidator2"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Location<font color="red"><b>*</b></font></span></td>
            <td valign="top" >
                <asp:DropDownList ID="ddlloc" runat="server" AutoPostBack="True" DataTextField="locationname"
                    DataValueField="locationid" CssClass="fr2">
                </asp:DropDownList>
                <asp:RangeValidator ID="rvloc" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please select location" ControlToValidate="ddlloc" Type="Integer"
                    MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Landmark<font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlland" runat="server" AutoPostBack="True" DataTextField="atmlandmarkname"
                    DataValueField="atmlandmarkid" CssClass="fr2">
                </asp:DropDownList>
                <asp:RangeValidator ID="rvland" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please select landmark" ControlToValidate="ddlland" Type="Integer"
                    MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator></td>
        </tr>
         <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">ATM Site <font color="red"><b>*</b></font></span></td>
            <td valign="top" >
                <asp:DropDownList ID="ddlsite" AutoPostBack =true  runat="server" DataTextField="atmsite" DataValueField="atmsiteid"
                    CssClass="fr2">
                </asp:DropDownList>     <asp:RangeValidator ID="rvsite" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please select site name" ControlToValidate="ddlsite" Type="Integer"
                    MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator></td>
        </tr>
        
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Atm <font color="red"><b>*</b></font></span></td>
            <td>
            <div id=dglevel>
                <asp:DataGrid Width="100%" runat="server" ID="dgchild" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true"  DataKeyField =atmid AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                      <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="5%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="5%"></ItemStyle>
                            <HeaderTemplate>
                            
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.atmid")%>'></asp:Label>
                                <asp:Label ID="lblstatus" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.statusid")%>'></asp:Label>
                                <asp:Label ID="lbllevelid" runat="server" Visible="false"  Text='<%#DataBinder.Eval(Container, "DataItem.atmlevel")%>'></asp:Label>
                                
                                                               
                                <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                     AlternateText="Delete" CommandName="Delete" Visible='<%#Session("IsDeleteAllowed")%>'
                                    CausesValidation="False" ID="cmddel"></asp:ImageButton>
                                    
                                     
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="13%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="13%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:Label runat="server" Text='ATM ID' ForeColor="Black" ID="Label1" NAME="Label1"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"Dataitem.atmnumber")%>'
                                    CssClass="normaltextsmaller" ID="Label2" NAME="Label2">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="13%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="13%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:Label runat="server" Text='Status' ForeColor="Black" ID="Label1" NAME="La"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"Dataitem.statusname")%>'
                                    CssClass="normaltextsmaller" ID="Labe" >
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="50%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="50%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:Label runat="server" Text='ATM Level' ForeColor="Black" ID="Label3" NAME="Label3"></asp:Label>
                                
                            </HeaderTemplate>
                            <ItemTemplate>
                             <asp:DropDownList ID="ddllevel" runat="server" CssClass="fr2" >
                            </asp:DropDownList>
                               <asp:Label runat="server" ID="lbllevel" CssClass="normaltextsmaller" Visible="False" Text='<%#DataBinder.Eval(Container,"DataItem.atmlevel")%>'></asp:Label>
                                </td>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
                </div>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    EnableClientScript="True" ShowSummary="True" HeaderText="We have found following Errors"
                    DisplayMode="BulletList"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                <tr>
                        <td width=40%>
                         
                        </td>
                        <td valign="top" align="left" width="10%"><asp:Button ID="btnsubmit" Text="Submit" runat="server" AccessKey="s" >
                                </asp:Button></td>
                        <td valign="top" align="left" width="10%">
                            <input id="btnclose" runat="server" type="button" value="Cancel" accesskey="c" name="btnclose" onclick="cancelme('../../../default.aspx');">
                        </td>
                        <td width="42%">
                            &nbsp;</td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;</td>
        </tr>
        <tr>
            <td align="center" colspan="2" width="100%">
                <!--#Include virtual="../../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
