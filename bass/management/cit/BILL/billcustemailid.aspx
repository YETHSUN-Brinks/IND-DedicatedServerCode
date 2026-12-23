<%@ Page Language="VB" AutoEventWireup="false" CodeFile="billcustemailid.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" Inherits="management_cit_BILL_billcustemailid" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;customer<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Billing Customer<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                        border="0">&nbsp;Email Info</font>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">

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
		
		function SelectAll(chkVal, idVal,conName) 
			    {
				    var conlength = conName.length;
				    var frm = document.forms[0];
    				
				    if (idVal.indexOf('conName') != -1 && chkVal == true)					
					      alert(5)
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

    <table class="tan-border" cellspacing="1" height="100" cellpadding="1" width="100%"
        border="0">
        <tr>
            <td colspan="3" class="tableHeaderText" align="left" bgcolor="#117fc0">
                <asp:Label ID="lbltitle" runat="server">You are adding City and Email Information</asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Billing Customer Name <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee" colspan="2">
                <asp:DropDownList runat="server" ID="ddlbillcust" DataValueField="billtocustomerid"
                    DataTextField="billtocustomer" AutoPostBack="True">
                </asp:DropDownList>
                <asp:RangeValidator ID="Rangevalidator1" ControlToValidate="ddlbillcust" runat="server"
                    CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Select Bill To Customer Name"
                    MaximumValue="99999" Type="Integer" MinimumValue="1"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">City <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" align="left" width="100%" bgcolor="#ffffff" colspan="2">
                <asp:DataGrid ID="dgatm" runat="server" BorderColor="#ffffff" BorderWidth="0 px"
                    AllowSorting="True" Font-Names="verdana" CellSpacing="0" CellPadding="2" BorderStyle="None"
                    AutoGenerateColumns="False" ShowFooter="true" DataKeyField="cityid" EnableViewState="True"
                    HeaderStyle-BackColor="#eeeeee" Width="100%" AllowPaging="true" PagerStyle-Mode="NumericPages" PageSize="10">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="85px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="75px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <%--<ItemTemplate>
                                
                                 <asp:CheckBoxList Runat="server" DataTextField="cityname" DataValueField="cityid" RepeatDirection="Horizontal"
									RepeatColumns="4" ID="chksrcity" CssClass="normalTextSmallerBold"></asp:CheckBoxList>
                            </ItemTemplate>--%>
                            <HeaderTemplate>
                                <asp:CheckBox ID="CheckAll" OnClick="javascript: return SelectAll(this.checked, this.id,'cbcity');"
                                    runat="server" />
                                <asp:Label ID="selectall" runat="server" Text='Select All' />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="cbcity" runat="server"/>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="City">
                            <HeaderStyle HorizontalAlign="Center" Width="75px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="75px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblcity" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.cityname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="ToEmail ID">
                            <HeaderStyle HorizontalAlign="Center" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            
                            <ItemTemplate>
                                <asp:TextBox ID="txttoemailid" MaxLength="500"  TextMode=MultiLine  Rows="3" CssClass="fr4" runat="server" Text=''>
                                </asp:TextBox>
                                <asp:regularexpressionvalidator id="revtoemailid" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txttoemailid"
										ErrorMessage="Please enter proper email Id" Display="Dynamic" ValidationExpression="\S+@\S+\.\S+"></asp:regularexpressionvalidator>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                       <asp:TemplateColumn HeaderText="CcEmail ID">
                            <HeaderStyle HorizontalAlign="Center" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            
                            <ItemTemplate>
                                <asp:TextBox ID="txtccemailid" MaxLength="500" TextMode=MultiLine Rows="3" CssClass="fr4" runat="server" Text=''>
                                </asp:TextBox>
                                <asp:regularexpressionvalidator id="revccemailid" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtccemailid"
										ErrorMessage="Please enter proper email Id" Display="Dynamic" ValidationExpression="\S+@\S+\.\S+"></asp:regularexpressionvalidator>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <%--<asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="150px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemTemplate>
                                <asp:Button ID="btnUpdate" CssClass="normaltextsmaller" Text='Update' runat="server"
                                    CommandName="Update"></asp:Button>
                            </ItemTemplate>
                        </asp:TemplateColumn>--%>
                    </Columns>
                </asp:DataGrid>
            </td>
        </tr>
        
        <tr>
            <td></td>
            <td vAlign="top" align="left" width="10%"><input id="btnupdate" accessKey="u" runat="server" type="button" value="Update" NAME="btnupdate">
            <input id="btncancel" accessKey="c" runat="server" type="button" value="Cancel" onclick="cancelme('billcustemail.aspx')" NAME="btncancel">
           </td>
        </tr>
        <tr>
        <td></td>
        <td><asp:Label ID="label1" runat="server" Font-Bold="true" Font-Size="Smaller"></asp:Label> </td>
        </tr>
    </table>
</asp:Content>
