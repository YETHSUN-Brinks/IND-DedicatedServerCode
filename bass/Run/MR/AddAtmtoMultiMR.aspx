<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.AddAtmtoMultiMR" CodeFile="AddAtmtoMultiMR.aspx.vb" MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
   <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Master Run<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Adding ATM to Multiple Master Run</font> 
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <script language="javascript">
<!--
function CheckValue(checkboxname)
	{
		var frm = document.forms[0];
		if (CountCB(checkboxname) == 0)
			{
				alert("Please Select atleast one Runno")
				return false;
			}
		for (i=0; i<frm.length; i++){
			if (frm.elements[i].name.indexOf(checkboxname) != -1){
					if(frm.elements[i].checked == true) {					        
					        var str=frm.elements[i].id;
					        var str1=str.substring(0,23);
					        var st=document.getElementById(str1+'lblst');
					        var et=document.getElementById(str1+'lblet');
					        var at=document.getElementById(str1+'txtat');
					        var starttime=document.getElementById(str1+'lblst')
					        var endtime=document.getElementById(str1+'lblet')
					      
					        
					        if(checkcblist(str,str1+'txtat',starttime.innerText,endtime.innerText)==false){
					        return false;
					        }
							i++;
						}
				}
				
			}
			
	   
	}
        
function checkcblist(chkb,txtat,st,et)
{

var chk=document.getElementById(chkb);
var at=document.getElementById(txtat)


if(chk.checked==false){
 alert("Please Select Runno");
    return false;
}


if(chk.checked==true){
    if(TestString(at.value)==false){
    
    alert("Please Enter a Time");
    at.focus();
    return false;
    
      }
      if(gettimevalidate(st,et,at)==false)
      {
      at.focus();
      return false;
      }
   else{
    return true;   
   }
}
return true;
 			

}
      
//-->
    </script>

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="Label1" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span></td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" AutoPostBack="True"
                                DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>&nbsp;&nbsp; <a href="javascript:GetUrl('<%=Application("APPLICATION_PATH")%>/management/branch/branch/editbranch.aspx?flg=3&amp;su=')">
                                <img alt="Add New Branch" src="../../images/new.gif" border="0"></a>
                            <asp:RangeValidator ID="Rangevalidator1" ControlToValidate="ddlbranch" runat="server"
                                CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Select Branch Name"
                                MaximumValue="99999" MinimumValue="1"></asp:RangeValidator></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Customer <font color="red"><b>*</b></font></span></td>
                        <td valign="top" bgcolor="#eeeeee">
                            <asp:DropDownList ID="ddlcustomer" AutoPostBack="True" runat="server" CssClass="fr2"
                                DataTextField="customername" DataValueField="customerid">
                            </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('<%=Application("APPLICATION_PATH")%>/management/branch/bcust/editbranchcustomer.aspx?flg=3&amp;su=')">
                                <img alt="Add New Customer" src="../../images/new.gif" border="0"></a>
                            <asp:RangeValidator ID="reqcustomer" ControlToValidate="ddlcustomer" runat="server"
                                CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Select Customer Name"
                                MaximumValue="99999" MinimumValue="1"></asp:RangeValidator>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Atm <font color="red"><b>*</b></font></span></td>
                        <td valign="top">
                            
                            <asp:DropDownList ID="ddlatm" runat="server" AutoPostBack="true" CssClass="fr2" DataTextField="atmnumber"
                                DataValueField="atmid">
                            </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('<%=Application("APPLICATION_PATH")%>/management/atm/atm/editatm.aspx?flg=3&amp;su=')">
                                <img alt="Add New Atm" src="../../images/new.gif" border="0"></a>
                            <asp:RangeValidator ID="Rangevalidator2" ControlToValidate="ddlatm" runat="server"
                                CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Select Atm"
                                MaximumValue="99999" MinimumValue="1"></asp:RangeValidator>
                                <span class="normalTextSmallerBold" ><font  color=purple>View ATM info</font>  </span>&nbsp;
                                     
                <a runat="server" id="acatm" >
                    <img alt="View Atm Information" src="../../images/icon_detail.gif" border="0"></a>
                                <asp:Label ID ="lblroute"  Visible =false runat =server ></asp:Label>
                                <asp:Label ID ="lblservice"  Visible =false runat =server ></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Shift <font color="red"><b>*</b></font></span></td>
                        <td valign="top" bgcolor="#eeeeee">
                            <asp:DropDownList ID="ddlshift" AutoPostBack="True" runat="server" CssClass="fr2"
                                DataTextField="shiftname" DataValueField="shiftid">
                            </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('<%=Application("APPLICATION_PATH")%>/management/branch/shift/editshift.aspx?flg=3&amp;su=')">
                                <img alt="Add New Shift" src="../../images/new.gif" border="0"></a>
                            <asp:RangeValidator ID="Rangevalidator3" ControlToValidate="ddlshift" runat="server"
                                CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Select Shift"
                                MaximumValue="99999" MinimumValue="1"></asp:RangeValidator>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">
                                Master Run<font color="red"> <b>*</b></font></span></td>
                        <td valign="top">
                          <asp:DataGrid ID="dgatm" runat="server" AllowPaging="False" BorderColor="#ffffff"
                    BorderWidth="0 px" AllowSorting="True" Font-Names="verdana" CellSpacing="0" CellPadding="2" BorderStyle="None"
                    AutoGenerateColumns="False" ShowFooter="true" DataKeyField="masterrunid" EnableViewState="True"
                    HeaderStyle-BackColor="#eeeeee" Width="100%">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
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
                        <asp:TemplateColumn HeaderText="Runno">
                            <HeaderStyle HorizontalAlign="Center" Width="75px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="75px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            
                            <ItemTemplate>
                                <asp:Label ID="lblatmid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.runno")%>'
                                    Visible="True" />
                                   
                                
                            </ItemTemplate>
                        </asp:TemplateColumn>
                         <asp:TemplateColumn HeaderText="StartTime">
                            <HeaderStyle HorizontalAlign="Center" Width="120px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="120px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            
                            <ItemTemplate>
                                 <asp:Label ID="lblst" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.starttime")%>' />
                                
                                
                            </ItemTemplate>
                        </asp:TemplateColumn>
                         <asp:TemplateColumn HeaderText="EndTime">
                            <HeaderStyle HorizontalAlign="Center" Width="120px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="120px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            
                            <ItemTemplate>
                                 <asp:Label ID="lblet" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.endtime")%>' />
                                
                                
                            </ItemTemplate>
                        </asp:TemplateColumn>
                       
                  <asp:TemplateColumn HeaderText="Service">
                            <HeaderStyle HorizontalAlign="Center" Width="120px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="120px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            
                            <ItemTemplate>
                                
                                <asp:DropDownList ID="ddlservice" DataValueField="servicetypeid" DataTextField="servicetype"
                                    runat="server" CssClass="fr2">
                                </asp:DropDownList>
                                
                            </ItemTemplate>
                        </asp:TemplateColumn>
                       
                        <asp:TemplateColumn HeaderText="Arrival Time">
                            <HeaderStyle HorizontalAlign="Center" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                           
                            <ItemTemplate>
                                <asp:TextBox ID="txtat" CssClass="fr4" runat="server" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="150px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemTemplate>
                                <asp:Button ID="btnUpdate" CssClass="normaltextsmaller" Text='Update' runat="server"
                                    CommandName="Update"></asp:Button>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="lblmodifiedby" runat="server">Added By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                        <td valign="top" bgcolor="#eeeeee">
                            <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="lblmodifiedon" runat="server">Added On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                        <td valign="top">
                            <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                                EnableClientScript="True" ShowSummary="True" HeaderText="We have found following Errors"
                                DisplayMode="BulletList"></asp:ValidationSummary>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <font color="red">
                                <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please select Vendor Name"
                                    Visible="False"></asp:Label></font></td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <font color="red">
                                <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                                    Visible="False"></asp:Label></font></td>
                    </tr>
                    <tr>
            <td align="center" width="100%" colspan="2">
            <table cellSpacing="2" cellPadding="3" width="100%" border="0">
											<tr>
												<td width="25%">&nbsp;</td>
												<td vAlign="top" align="left" width="8%"> <asp:Button ID="btnsubmit" Text="Update All" runat="server" AccessKey="S"></asp:Button></td>
												<td vAlign="top" align="left" width="10%"><input onclick="cancelme('../../default.aspx')" type="button" value="Cancel"></td>
												<td width="42%"></td>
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
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
               <span class="normalTextSmaller"><font color="red"><b>*</b></font>Cancel : <b>ALT+C</b></span>
								</td>
        </tr>
                </table>
            
</asp:Content>
