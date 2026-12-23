<%@ Page Language="C#" AutoEventWireup="true" CodeFile="traddorder.aspx.cs" Inherits="Run_TR_traddorder"  %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>

<link href="../../Css/Styles.css" rel="stylesheet" type="text/css" />

<%-- <link href="<%=Application("APPLICATION_PATH")%>/css/styles.css" type="text/css" rel="stylesheet" />--%>
     
<head id="Head1" runat="server" >
    <title>Add Job in Route</title>
    <style type="text/css">
        .style1
        {
            width: 5%;
            height: 23px;
        }
        .style2
        {
            width: 14%;
            height: 23px;
        }
        .style3
        {
            width: 8%;
            height: 25px;
        }
        .style4
        {
            width: 5%;
            height: 42px;
        }
        .style5
        {
            width: 3%;
            height: 15px;
        }
        .style6
        {
            width: 14%;
            height: 25px;
        }
        
         .styleaddres
        {
            width: 3%;
            height: 25px;
            border-top-color:Blue;
        }
    </style>
</head>

<body id="Body1" topmargin="0" leftmargin="0" runat="server" >
    <form id="form1" runat="server">


    <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
        <tr>
            <td width="100%" colspan="2" align="left" valign="middle" background="../../images/top1bg.gif"
                height="58">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="10%" valign="top">
                            <asp:Image runat="server" ID="imglogo" ImageUrl="../../Images/logo.gif" />
                        </td>
                        <td width="100%">
                            <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                <tr>
                                    <td width="100%" align="center">
                                        <asp:Label ID="lblprjname" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="100%" valign="bottom">
                                        <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                            <tr>
                                                <td width="70%">
                                                    &nbsp;
                                                </td>
                                                <td>
                                                    <a href="#" runat="server" id="athelp" title="Help">Help</a>
                                                </td>
                                                <td>
                                                    <a href="#" title="Contact" runat="server" id="atcontact">Contact</a>
                                                </td>
                                                <td>
                                                    <a href="~/logout.aspx" title="Sign out" runat="server" id="atso">Sign Out</a>
                                                </td>
                                                <td class="li">
                                                    <b>Login:<asp:Label runat="server" ID="lblusername"></asp:Label>
                                                    </b>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="2" height="1" bgcolor="#0066cc">
               <%-- <img src="../images/0x0.gif" border="0" height="1">--%>
            </td>
        </tr>
        <tr >
            <td width="100%" colspan="2" height="19px" bgcolor="#8caee1" valign="top">
                <table cellspacing="0" cellpadding="0" border="0"  width="100%">
                    <tr>
                        <td colspan="2" align="left"  valign="top">
                            <img alt="" hspace="0" src="../../Images/arrow1.gif" border="0" /><font face="arial"
                                size="2">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;
                                <img alt="" hspace="0" src="../../Images/arrow1.gif" border="0" /><font face="arial"
                                size="2">&nbsp;<a href="traddorder.aspx" title="Home">Add Job in DailyRun</a></font>
                        </td>
                        <td >
                         
                            <%--<BA:approveatm ID="Approveatm1"  Visible ="true" runat="server"/>--%>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
      <tr>
            <td colspan="2" height="1" bgcolor="#0066cc">
               <%-- <img src="../images/0x0.gif" border="0" height="1">--%>
            </td>
        </tr>
        <tr>
            <td bgcolor="#ffffff" width="80%" valign="top">
                <table cellpadding="0" cellspacing="0" border="0" width="100%">
                    <tr>
                        <td align="center">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

         
        
    </table>

      
      <table style="width: 100%; height: 12%;  background-color:White" cellspacing="0"   align="center">
    <tr>
       <td class="normalTextSmallerBold" >
         Run Date:
       </td>
       <td class="normalTextSmaller" align="left" >
       <asp:Label ID="lblrundate" runat="server"   ></asp:Label>
       </td>
       
       <td class="normalTextSmallerBold"  >
        Branch:
       </td>
       <td class=" normalTextSmaller" align="left" >
        <asp:DropDownList ID="ddlbranch" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlbranch_SelectedIndexChanged"  ></asp:DropDownList>           
       </td> 
        
     
        
         <td class="normalTextSmallerBold" >
        Route No :
       
       </td>
        <td class="normalTextSmaller" align="left" >
            <asp:DropDownList ID="ddlroute" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlroute_SelectedIndexChanged"  ></asp:DropDownList>  
        </td> 
       
    </tr>
    
    <tr>
      
       <td class="normalTextSmallerBold">
        Vehicle no : 
       </td>
       <td class="normalTextSmaller" align="left" >
       <asp:Label ID="lblvehicleno" runat="server"  ></asp:Label>
       </td>
      
        
       <td class="normalTextSmallerBold">
       Vehicle Type : 
       </td>
       <td class=" normalTextSmaller" align="left" >
       <asp:Label ID="lblvehicletype" runat="server"   ></asp:Label>
       </td>
      
      
        <td class="normalTextSmallerBold">
        First Custodian :
       </td>
       <td class="normalTextSmaller" align="left" >
       <asp:Label ID="lblFirstCustodian" runat="server"  ></asp:Label>
       </td>
       
       
       
     
    
    
    </tr>
     
      <tr>
            <td bgcolor="#0066cc" colspan="2" height="1">
                <img height="1" src="../../images/0x0.gif" border="0"></td>

                <td bgcolor="#0066cc" colspan="2" height="1">
                <img height="1" src="../../images/0x0.gif" border="0"></td>

                 <td bgcolor="#0066cc" colspan="2" height="1">
                <img height="1" src="../../images/0x0.gif" border="0"></td>

        </tr>
   
    </table> 

   
    


    <ajaxToolkit:ToolkitScriptManager ID="toolkitScriptManager1" runat="server">
    </ajaxToolkit:ToolkitScriptManager>

    <asp:HiddenField runat="server" ID="Hdnatmofficer1empid"  />
    <asp:HiddenField runat="server" ID="Hdnatmofficer2empid"  />
    <asp:HiddenField runat="server" ID="HdnBranchid"  />
    <asp:HiddenField runat="server" ID="HdnRundate"  />
    <asp:HiddenField runat="server" ID="Hdnreturnval" />
    <asp:HiddenField runat="server" ID="HdnDailyrunid" />
    <asp:HiddenField runat="server" ID="HdnuserID" />
    <asp:HiddenField runat="server" ID="HdnisCompleted" />
    
    
     <table class="tan-border" cellspacing="0" cellpadding="0" width="100%" border="0" align="left" >
          
          <tr>

             <td valign="top">
                <table cellspacing="2" cellpadding="0" width="100%" border="0">
                <tr>
                <td class="normalTextSmallerBold" valign="top" width="20%" >
                   JOB From Date :
                </td>
                <td class="normalTextSmallerBold" valign="top" width="20%">
                   JOB To Date :
                </td>
                <td class="normalTextSmallerBold" valign="top" width="15%">
                   JOB Type :
                </td>
                <td class="normalTextSmallerBold" valign="top" width="15%">
                   Customer :
                </td>
                <td class="normalTextSmallerBold" valign="top" width="15%">
                  JOB # :
                </td>
                <td class="normalTextSmallerBold" valign="top" width="15%">
                  Customer Ref. No :
                </td>


                <td class="smlheading" valign="top" width="15%">
                    <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="Label2" runat="server" Visible="False"></asp:Label>
                </td>
                </tr>
                
               
         
            <tr>
                <td valign="top" align="left" width="20%">
                    <asp:TextBox ID="txtfrompickup" CssClass="fr2" runat="server" MaxLength="10" Enabled="true" ></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter Date" ControlToValidate="txtfrompickup"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revsdate" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. 01/02/2005" ControlToValidate="txtfrompickup"
                        ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                </td>
               <td valign="top" align="left" width="20%">
                    <asp:TextBox ID="txttopickup" CssClass="fr2" runat="server"  MaxLength="10" Enabled="true" ></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter Date" ControlToValidate="txttopickup"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. 01/02/2005" ControlToValidate="txttopickup"
                        ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                </td>

                <td valign="top" align="left" width="15%">
                  <asp:DropDownList ID="ddljobtype" runat="server">
                      <asp:ListItem Text="ALL" Value="ALL" ></asp:ListItem>
                      <asp:ListItem Text="PICKUP" Value="PICKUP" ></asp:ListItem>
                      <asp:ListItem Text="DELIVERY" Value="DELIVERY" ></asp:ListItem>
                  </asp:DropDownList>  
                </td>

              
              

                <td valign="top" align="left" width="15%">
                    <asp:DropDownList ID="ddlcustomer" runat="server" Width="190" DataTextField="customername"
                        DataValueField="customerid" CssClass="fr2" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlcustomer_SelectedIndexChanged"
                         >
                    </asp:DropDownList>
                </td>
                <td valign="top" align="left" width="15%">
                  <asp:TextBox ID="txtorderno" CssClass="fr2" runat="server"></asp:TextBox>
                
                 </td>

                <td valign="top" align="left" width="15%">
                  <asp:TextBox ID="txtpouchno" CssClass="fr2" runat="server"></asp:TextBox>
                
                 </td>
                
                
                <td valign="top" align="left" width="15%">
                    <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../images/search1.gif" AlternateText="Search"
                     OnClick="ibsearch_Click"    AccessKey="s"  CausesValidation="false"></asp:ImageButton>
                    
                </td>
            </tr>
            
               </table>
               </td> 
          
          
          </tr>  

          <tr>
          <td height="200" valign="top" colspan="2" bgcolor="#ffffff">
          
            <asp:GridView ID="dlrgrid" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee" 
                        CssClass="CssGV" GridLines="Vertical" Font-Size="Small"  ShowHeaderWhenEmpty="true"
                        EmptyDataText="No Records Found" RowStyle-CssClass="rowHover" AlternatingRowStyle-CssClass="rowHover"
                        EnableViewState="True" AutoGenerateColumns="False" BorderStyle="None" CellSpacing="0"
                        Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff"
                        AllowPaging="True" PageSize="30" 
                        OnPageIndexChanging="dlrgrid_PageIndexChanging" 
                        OnRowCommand="dlrgrid_RowCommand"  AlternatingRowStyle-BackColor="#eeeeee">
                        <Columns>
                            <asp:TemplateField>
                                <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle"
                                    Width="3%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Left" Width="3%" CssClass="grid-edit-column"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkboxSelectAll" runat="server" AutoPostBack="true" OnCheckedChanged="chkboxSelectAll_CheckedChanged" />
                                </HeaderTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkEmp" runat="server"   />

                                    <asp:HiddenField ID="HdnOrderid" runat="server"  Value='<%#Bind("orderid")%>'   />

                                    <asp:HiddenField ID="HdnPickupid" runat="server"  Value='<%#Bind("pickupid")%>'   />

                                    <asp:HiddenField ID="HdnDeliveryid" runat="server"  Value='<%#Bind("deliveryid")%>'   />
                               
                                    <asp:HiddenField ID="HdnCustomer" runat="server" Value='<%#Bind("customername") %>' />

                                    
                                    <asp:HiddenField ID="HdnAddress" runat="server" Value='<%#Bind("address") %>' />   
                                
                                    
                                    <asp:HiddenField ID="HdnWeight" runat="server" Value='<%#Bind("Weight") %>' /> 

                                    <asp:HiddenField ID="Hdncustomerrefno" runat="server" Value='<%#Bind("customer_ref_no") %>' /> 

                                    <asp:HiddenField ID="hdnjobtype" runat="server" Value='<%#Bind("jobtype") %>' /> 

                                    
                                    
                                    
                             
                                </ItemTemplate>
                            </asp:TemplateField>
                   
                           
                          
                           <asp:BoundField HeaderStyle-CssClass="grid-header" ItemStyle-Width="4%" HeaderStyle-Width="4%" HeaderText="JOB #"
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" DataField="orderid"
                                ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Left"  ItemStyle-Font-Size="10px"  />

                           <asp:BoundField HeaderStyle-CssClass="grid-header" ItemStyle-Width="6%" HeaderStyle-Width="6%" HeaderText="Cust Ref #"
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" DataField="customer_ref_no"
                                ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Left"  ItemStyle-Font-Size="10px"  />     
                        
                            <asp:BoundField HeaderStyle-CssClass="grid-header" ItemStyle-Width="14%" HeaderStyle-Width="14%" HeaderText="Customer"
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Left"
                                DataField="customername" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Left" /> 
                            
                            <asp:BoundField HeaderStyle-CssClass="grid-header" ItemStyle-Width="5%" HeaderStyle-Width="5%" HeaderText="Job Date"
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Left"
                                DataField="jobdate" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Left" /> 

                            <asp:BoundField HeaderStyle-CssClass="grid-header" ItemStyle-Width="5%" HeaderStyle-Width="5%" HeaderText="Job Type"
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Left"
                                DataField="jobtype" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Left" /> 
                                
          

                           <asp:BoundField HeaderStyle-CssClass="grid-header" ItemStyle-Width="27%"    HeaderStyle-Width="27%" HeaderText="Address"
                                 HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7"   ItemStyle-Wrap="true"
                                DataField="Address" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left" />
                              
                                
                                <asp:BoundField HeaderStyle-CssClass="grid-header" ItemStyle-Width="4%" HeaderStyle-Width="4%" HeaderText="Qty"
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" ItemStyle-Wrap="false"
                                DataField="quantity" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left"  /> 

                                <asp:BoundField HeaderStyle-CssClass="grid-header" ItemStyle-Width="8%" HeaderStyle-Width="8%" HeaderText="Gross Weight"
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" ItemStyle-Wrap="false"
                                DataField="Weight" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left" /> 

                            <asp:BoundField HeaderStyle-CssClass="grid-header" ItemStyle-Width="7%" HeaderStyle-Width="7%" HeaderText="Net Weight"
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" ItemStyle-Wrap="false"
                                DataField="netweight" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left" /> 

                            <asp:BoundField HeaderStyle-CssClass="grid-header" ItemStyle-Width="10%" HeaderStyle-Width="10%" HeaderText="Commodity"
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" ItemStyle-Wrap="false"
                                DataField="commodity" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left"  /> 
 
                            
                            <asp:TemplateField HeaderText="ETA">
                                <HeaderStyle HorizontalAlign="Left"  CssClass="grid-header" ForeColor="#337ab7"
                                    Font-Underline="false" Width="5%" VerticalAlign="Middle" Font-Size="Smaller" ></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" CssClass="grid-first-item" VerticalAlign="Middle"
                                    Width="5%"></ItemStyle>
                                <ItemTemplate>
                                    <asp:TextBox ID="txtETA" runat="server"  Width="50"  CssClass="fr2" ></asp:TextBox>
                                    <asp:RegularExpressionValidator runat="server" ValidationGroup="V" id="rexNumber" Display="Dynamic" controltovalidate="txtETA" validationexpression="^(?:[01]\d|2[0-3]):[0-5]\d$" errormessage="Please enter proper time 23:59" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            
     
                            
                            <asp:TemplateField HeaderText="Action">
                                <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" ForeColor="#337ab7"
                                    Font-Underline="false" Width="5%" VerticalAlign="Middle" Font-Size="Smaller" ></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" CssClass="grid-first-item" VerticalAlign="Middle"
                                    Width="4%"></ItemStyle>
                                <ItemTemplate>
                                    <asp:Button ID="btnsave" runat="server" ValidationGroup="V" Text="Save" CommandName="Add" CausesValidation="true"
                                        Enabled="true"  CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            
                        </Columns>
                    </asp:GridView>
          
          </td>

          
          </tr>

          <tr>
          
          <td align="center" >
                <asp:Button ID="btnsaved" runat="server" Text="Save" Enabled="false" Width="100px" Font-Bold="true"
                        CausesValidation="false"  class="btn-primary"  OnClick="btnsaved_Click"  />
                      
                 &nbsp; &nbsp;&nbsp;                        
                 <asp:Button ID="Btncancel" runat="server" Text="Cancel" Width="100px" Font-Bold="true" 
                         class="btn-primary" CausesValidation="false" OnClick="Btncancel_Click"   />
           </td>
          
          </tr>


            
            
     </table>


    </form>
</body>

