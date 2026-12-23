<%@ Page Language="C#" AutoEventWireup="true" CodeFile="traddcase.aspx.cs" Inherits="Run_TR_traddcase" %>


<head id="Head1" runat="server" >
    <title>Untitled Page</title>
    <link href="../../Css/Styles.css" rel="stylesheet" type="text/css" />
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
        .style7
        {
            width: 7%;
            height: 15px;
        }
        .style8
        {
            width: 7%;
            height: 23px;
        }
        .style11
        {
            width: 11%;
            height: 25px;
        }
        .style12
        {
            width: 11%;
            height: 23px;
        }
        .style13
        {
            width: 9%;
            height: 25px;
        }
        .style14
        {
            width: 9%;
            height: 23px;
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
                                size="2">&nbsp;<a href="/default.aspx" title="Home">Home</a></font>&nbsp;
                                <img alt="" hspace="0" src="../../Images/arrow1.gif" border="0" /><font face="arial"
                                size="2">&nbsp;<a href="traddcase.aspx" title="Home">Add Cases in DailyRun</a></font>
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
       <td style="background-color:" class="lihead" >
         Run Date:
       </td>
       <td style="background-color:" align="left" class="li">
       <asp:Label ID="lblrundate" runat="server"  ></asp:Label>
       </td>
       
       <td style="background-color:" class="lihead"  >
        Branch:
       </td>
       <td style="background-color:" align="left" class="li">
       <asp:Label ID="lblBranch" runat="server"  ></asp:Label>
      </td> 
        
       <%-- <td style="background-color:" class="style3" >
        Bill To Customer :
       </td>
        <td style="background-color:" align="left"  class="style6">
         <asp:Label ID="lblbilltocustomer" runat="server"   ></asp:Label>
        </td> --%>
        
        
         <td style="background-color:" class="lihead" >
       Vehicle Type : 
       </td>
        <td style="background-color:" align="left" class="li">
         <asp:Label ID="lblvehicletype" runat="server"  ></asp:Label>
        </td> 
       
    </tr>
    
    <tr>
      
       <td style="background-color:" class="lihead">
        Vehicle no : 
       </td>
       <td style="background-color:" align="left" class="li">
       <asp:Label ID="lblvehicleno" runat="server"  ></asp:Label>
       </td>
      
        
       <td style="background-color:" class="lihead">
       Route No :
       </td>
       <td style="background-color:" align="left" class="li">
       <asp:Label ID="lblRunNumber" runat="server"  ></asp:Label>
       </td>
      
      
        <td style="background-color:" class="lihead">
        First Custodian :
       </td>
       <td style="background-color:" align="left"  class="li">
       <asp:Label ID="lblFirstCustodian" runat="server"  ></asp:Label>
       </td>
       
       
       
       <%--<td style="background-color:" class="style1">
        Arrival Time :
       </td>
       <td style="background-color:" align="left" class="style2">
       <asp:Label ID="lblarrivaltime" runat="server"  ></asp:Label>
       </td>--%>
    
    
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
    <asp:HiddenField runat="server" ID="HdnBranchid"  />
    <asp:HiddenField runat="server" ID="HdnRundate"  />
    <asp:HiddenField runat="server" ID="Hdnreturnval" />
    <asp:HiddenField runat="server" ID="HdnDailyrunid" />
    <asp:HiddenField runat="server" ID="HdnuserID" />
  
    
     <table class="tan-border" cellspacing="0" cellpadding="0" width="100%" border="0" align="left" >
          
          <tr>

             <td valign="top">
                <table cellspacing="2" cellpadding="0" width="100%" border="0">
                <tr>
              
                <td class="smlheading" valign="top" width="15%">
                   <b> Branch</b></td>
                <td class="smlheading" valign="top" width="15%">
                   <b>Delivery From Date</b>
                </td>
                <td class="smlheading" valign="top" width="15%">
                   <b> Delivery To Date</b>
                </td>
                 <td class="smlheading" valign="top" width="15%">
                  <b>Company</b> 
                </td>
                <td class="smlheading" valign="top" width="15%">
                  <b>Entity</b> 
                </td>
                <td class="smlheading" valign="top" width="15%">
                    <b>Case No</b>
                </td>
                <td class="smlheading" valign="top" width="15%">
                    <b>Kit No</b>
                </td>


                <td class="smlheading" valign="top" width="15%">
                    <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="Label2" runat="server" Visible="False"></asp:Label>
                </td>
                </tr>
                
               
         
            <tr>
               
               <td valign="top" align="left" width="15%">
                       <asp:DropDownList ID="ddlBranch" runat="server" Width="190" DataTextField="branchname"
                        DataValueField="branchid" CssClass="fr2" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlcustomer_SelectedIndexChanged"
                        >
                    </asp:DropDownList>
                   
                </td>

                <td valign="top" align="left" width="15%">
                    <asp:TextBox ID="txtfromdelivery" CssClass="fr2" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter Date" ControlToValidate="txtfromdelivery"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. 01/02/2005" ControlToValidate="txtfromdelivery"
                        ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                </td>

              
               <td valign="top" align="left" width="15%">
                    <asp:TextBox ID="txttodelivery" CssClass="fr2" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter Date" ControlToValidate="txttodelivery"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. 01/02/2005" ControlToValidate="txttodelivery"
                        ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                </td>


                <td valign="top" align="left" width="15%">
                    <asp:DropDownList ID="ddlcompany" runat="server" Width="190" CssClass="fr2" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlcompany_SelectedIndexChanged"
                        >
                    </asp:DropDownList>
                </td>

                <td valign="top" align="left" width="15%">
                    <asp:DropDownList ID="ddlcustomer" runat="server" Width="190" CssClass="fr2" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlcustomer_SelectedIndexChanged"
                        >
                    </asp:DropDownList>
                </td>
                <td valign="top" align="left" width="15%">
                  <asp:TextBox ID="txtcase" CssClass="fr2" runat="server"></asp:TextBox>
                
                 </td>

                <td valign="top" align="left" width="15%">
                  <asp:TextBox ID="txtkit" CssClass="fr2" runat="server"></asp:TextBox>
                
                 </td>
                
                
                <td valign="top" align="left" width="15%">
                    <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../images/search1.gif" AlternateText="Search"
                     OnClick="ibsearch_Click"    AccessKey="s"  CausesValidation="false" Height="18px"></asp:ImageButton>
                    
                </td>
            </tr>
            
               </table>
               </td> 
          
          
          </tr>  

          <tr>
          <td height="200" valign="top" colspan="2" bgcolor="#ffffff">

          







          
            <asp:GridView ID="dlrgrid" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"  
                        CssClass="CssGV" GridLines="Vertical" Font-Size="Small" ShowHeaderWhenEmpty="true"
                        EmptyDataText="No Records Found" RowStyle-CssClass="rowHover" AlternatingRowStyle-CssClass="rowHover"
                        EnableViewState="True" AutoGenerateColumns="False" BorderStyle="None" CellSpacing="0"
                        Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff"
                        AllowPaging="True" PageSize="30" 
                        OnPageIndexChanging="dlrgrid_PageIndexChanging" 
                        OnRowCommand="dlrgrid_RowCommand" onrowdatabound="dlrgrid_RowDataBound">
                      
                        
                        <HeaderStyle Font-Bold="True" Width="80px" Font-Underline="false"></HeaderStyle>
                        <Columns>
                            <asp:TemplateField>
                                <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle"
                                    Width="5%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Center" Width="5%" CssClass="grid-edit-column"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkboxSelectAll" runat="server" AutoPostBack="true" OnCheckedChanged="chkboxSelectAll_CheckedChanged" />
                                    
                                </HeaderTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkEmp" runat="server" AutoPostBack="true"  OnCheckedChanged="chkEmp_CheckedChanged" />
                                   
                                </ItemTemplate>
                            </asp:TemplateField>
                       <%--     <asp:TemplateField HeaderText="dlrid" Visible="false">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="8%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Center" Width="8%"></ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lbldlrid" runat="server" Text='<%# Eval("dlrid") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                           
                          
                          <%-- <asp:BoundField  ItemStyle-Width="5%" HeaderStyle-Width="5%" HeaderText="CaseId"   HeaderStyle-CssClass="grid-header"
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" DataField="caseid"  HeaderStyle-HorizontalAlign="Left" 
                                ItemStyle-HorizontalAlign="Left" ItemStyle-Font-Size="10px"  />--%>
                                 <asp:BoundField  ItemStyle-Width="5%" HeaderStyle-Width="5%" HeaderText="CaseId"   HeaderStyle-CssClass="grid-header"
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" DataField="Auto_CaseId"  HeaderStyle-HorizontalAlign="Left" 
                                ItemStyle-HorizontalAlign="Left" ItemStyle-Font-Size="10px"  />

                                
                         <%--   <asp:BoundField ItemStyle-Width="2%" HeaderStyle-Width="8%" HeaderText="Billing Customer"
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" DataField="billtocustomer"
                                ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="10px" />--%>
                                
                            <asp:BoundField ItemStyle-Width="15%" HeaderStyle-Width="15%" HeaderText="Customer Name" HeaderStyle-CssClass="grid-header"
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center" 
                                DataField="customername" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center" />  
                                


                             <asp:BoundField ItemStyle-Width="20%"   HeaderStyle-Width="20%" HeaderText="Address" HeaderStyle-CssClass="grid-header"
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Left" 
                                DataField="address" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Left"   />
                                
                                 <asp:BoundField ItemStyle-Width="8%" HeaderStyle-Width="8%" HeaderText="Delivery Date" HeaderStyle-CssClass="grid-header"
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Left" 
                                DataField="DeliveryDate" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Left" /> 
                                
                                
                                <asp:BoundField ItemStyle-Width="8%" HeaderStyle-Width="8%" HeaderText="Case No" HeaderStyle-HorizontalAlign="Center" 
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" ItemStyle-Wrap="false"  HeaderStyle-CssClass="grid-header"
                                DataField="caseno" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center" /> 

                                <asp:BoundField ItemStyle-Width="18%" HeaderStyle-Width="8%" HeaderText="Beneficiary Name" HeaderStyle-CssClass="grid-header"
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Left" 
                                DataField="Benificiaryname" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Left" /> 



                                <asp:BoundField ItemStyle-Width="8%" HeaderStyle-Width="8%" HeaderText="Kit No" HeaderStyle-CssClass="grid-header"
                                HeaderStyle-Font-Size="12px" HeaderStyle-ForeColor="#337ab7" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Left" 
                                DataField="kitno" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Left" />
                                
                                                      
                        
                            
                             <asp:TemplateField HeaderText="Service Type">
                                <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" ForeColor="#337ab7"
                                    Font-Underline="false" Width="8%" VerticalAlign="Middle" Font-Size="Smaller" ></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" CssClass="grid-first-item" VerticalAlign="Top"
                                    Width="8%"></ItemStyle>
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlserviceType" runat="server"  Width="190"  CssClass="fr2" AutoPostBack="true" ></asp:DropDownList>

                                  
                                </ItemTemplate>
                            </asp:TemplateField>
                          
                            <asp:TemplateField HeaderText="Arrival Time">
                                <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" ForeColor="#337ab7"
                                    Font-Underline="false" Width="8%" VerticalAlign="Middle" Font-Size="Smaller" ></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" CssClass="grid-first-item" VerticalAlign="Top"
                                    Width="8%"></ItemStyle>
                                <ItemTemplate>

                              <asp:HiddenField ID="Hdncaseid" runat="server"  Value='<%#Bind("caseid")%>'   />
                               
                              <asp:HiddenField ID="HdnCustomer" runat="server" Value='<%#Bind("Customername") %>' />
                                
                              <asp:HiddenField ID="HdnAddress" runat="server" Value='<%#Bind("address") %>' />   
                                
                              <asp:HiddenField ID="HdnDeliverydate" runat="server" Value='<%#Bind("Deliverydate") %>' /> 
                                  
                              <asp:HiddenField ID="Hdncaseno" runat="server" Value='<%#Bind("caseno") %>' /> 
                                    
                              <asp:HiddenField ID="Hdnkitno" runat="server" Value='<%#Bind("kitno") %>' /> 

                              <asp:HiddenField ID="Hdnbranchname" runat="server" Value='<%#Bind("branchname") %>' /> 

                              <asp:HiddenField ID="HdnBenificiaryname" runat="server" Value='<%#Bind("Benificiaryname") %>' /> 

                             <asp:HiddenField ID="Hdnservicetypeid" runat="server"  /> 

                             <asp:HiddenField ID="Hdnarrivaltime" runat="server"  /> 
                             

                               <asp:TextBox ID="txtarrvialtime" runat="server" 
                                     Width="70px" MaxLength="5"   ></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="reqarrvialtime" runat="server" ErrorMessage="*" ControlToValidate="txtarrvialtime"></asp:RequiredFieldValidator>--%>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidatorarr" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter proper time" ControlToValidate="txtarrvialtime"
                        ValidationExpression="([01]?[0-9]|2[0-3]):[0-5][0-9]"></asp:RegularExpressionValidator>

                                </ItemTemplate>
                            </asp:TemplateField>
                            
     
                            
                            <asp:TemplateField HeaderText="Action">
                                <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" ForeColor="#337ab7"
                                    Font-Underline="false" Width="4%" VerticalAlign="Middle" Font-Size="Smaller" ></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" CssClass="grid-first-item" VerticalAlign="Top"
                                    Width="4%"></ItemStyle>
                                <ItemTemplate>
                                    <asp:Button ID="btnsave" runat="server" Text="Save" CommandName="Add" CausesValidation="false"
                                        Enabled="true"  CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            
                        </Columns>
                    </asp:GridView>
          
          </td>

          
          </tr>

          <tr>
          
          <td align="center" >
                <asp:Button ID="btnsaved" runat="server" Text="Save" Width="100px" Font-Bold="true"
                        CausesValidation="false"  class="btn-primary"  OnClick="btnsaved_Click"  />
                      
                 &nbsp; &nbsp;&nbsp;                        
                 <asp:Button ID="Btncancel" runat="server" Text="Cancel" Width="100px" Font-Bold="true" 
                         class="btn-primary" CausesValidation="false" PostBackUrl="~/default.aspx"  />
           </td>
          
          </tr>


            
            
     </table>


    </form>
</body>

