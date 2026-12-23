<%@ Page Language="VB" AutoEventWireup="false"  MasterPageFile ="~/MPBASSMain.master" CodeFile="empApprove.aspx.vb" Inherits="BASS.empApprove" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="Content1">
   <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Employee Master<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Employee Detail</font> 
</asp:Content>

<asp:Content runat =server ContentPlaceHolderID =CPH2 ID="Content2">
  <script language =javascript >
  function Close()
  {
    var frm=document.getElementById('<%=EmployeeFormView.ClientID %>');
     var lbsms=document.getElementById('<%=lbsms.ClientID %>');
     lbsms.value="";
    frm.visible=false;
    return true;
    
  }
  
  function getdateValidate(Objdatejoin,objdatebirth){
  var myDate=new Date();											//System Date
  var mytxtDate=new Date();
  var mytxtDate1=new Date();
  var txtjoin=eval("document.all.ctl00_CPH2_"+Objdatejoin+".value"); 
  var txtbirth=eval("document.all.ctl00_CPH2_"+objdatebirth+".value");
  var txtValue=txtjoin.split('/');											
    mytxtDate.setFullYear(txtValue[2],(txtValue[1]-1),txtValue[0])	;
    var txtValue1=txtbirth.split('/');											
    mytxtDate1.setFullYear(txtValue1[2],(txtValue1[1]-1),txtValue1[0]);
  
    var firstYear = myDate.getYear();
    var secondYear = mytxtDate1.getFullYear();
    
    if (myDate <= mytxtDate){
            alert("Date should not be greater than current date");
			eval("document.all.ctl00_CPH2_"+Objdatejoin+".focus();");
			return false;
    }
    
    if(myDate <= mytxtDate1)
			{
				alert("Date should not be greater than current date");
				eval("document.all.ctl00_CPH2_"+ objdatebirth+".focus();");
				//alert();
				return false;
				
			}
//			 if(mytxtDate != mytxtDate1)
//			{
//				alert("Date should not be equal");
//				eval("document.all.ctl00_CPH2_"+ objdatebirth+".focus();");
//				//alert();
//				return false;
//				
//			}
		if (firstYear - secondYear < 18)// || firstYear - secondYear > 18)
		 {
			alert("Date of Birth should have 18 years difference from Current Date ");
			return false;
			}	
			return true;
  
  }
  
	
  </script>
<table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>
													
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
											<td class="smlheading" valign="top" width="20%">Employee Code</td>
											<td class="smlheading" valign="top" width="18%">Employee Name</td>
											<td class="smlheading" valign="top" width="18%">Branch</td>
											
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											<td valign="top">
											<asp:TextBox ID="txtempcode" Runat="server"  CssClass="fr2" MaxLength ="10">	</asp:TextBox>	</td> 										
											
											<td valign="top">
											<asp:TextBox ID="txtfname" Runat="server"  CssClass="fr2" MaxLength ="50">	</asp:TextBox>
											</td>
											<td valign="top">
											<asp:dropdownlist ID="ddlbranch" Runat="server"  CssClass="fr2" DataTextField="branchname" DataValueField="branchid"></asp:dropdownlist>
											</td>
										   
											<td>
												<asp:ImageButton  Runat=server ID="ibsearch" ImageUrl="../../../images/search1.gif" AlternateText="Search" AccessKey ="s"></asp:ImageButton>
											</td>
										</tr>
									</table>
								</td>
							
							
							<tr>
			<td valign="top" align ="left">
			<table cellspacing="2" cellpadding="1" width="100%" border="0">
                    <tr>
                        <td valign="top" width="50%">
                            <table cellspacing="2" cellpadding="1" width="100%" border="0">
                                <tr>
                                <tr>
                                    <td valign="top">
              <asp:GridView ID="EmployeesGridView"  runat="server"  SelectedIndex =0 PageIndex ="0"   DataKeyNames="employeeid" 
                 Width="100%"  HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
               <PagerStyle CssClass="smlheading"></PagerStyle>
			   <rowstyle  CssClass="normalTextSmaller" />
			      <headerstyle Font-Bold="True" CssClass="grid-header" />
               <alternatingrowstyle  CssClass="normalTextSmaller" BackColor="#EEEEEE"/>
					
                <Columns>
                      
                 <asp:ButtonField  HeaderStyle-CssClass ="grid-header" ButtonType= "Image" ImageUrl ="~/images/approve.GIF" Text ="Approve" CommandName="Approve"/>
                 <asp:ButtonField  HeaderStyle-CssClass ="grid-header" ButtonType= "Image" ImageUrl ="~/images/icon-pencil.gif" Text="Edit" CommandName="Select" />
                   
                  
                    <asp:BoundField  HeaderStyle-CssClass ="grid-header" ControlStyle-CssClass ="normalTextSmaller" SortExpression =employeeid  Visible =false DataField="employeeid" />
                    <asp:BoundField SortExpression ="firstname" ControlStyle-CssClass ="normalTextSmaller" HeaderStyle-CssClass ="grid-header"  DataField="firstname"  HeaderText="First Name" />  
                   <asp:BoundField DataField="lname" ControlStyle-CssClass ="normalTextSmaller" HeaderStyle-CssClass ="grid-header"   SortExpression =lname HeaderText="Last Name"/>                        
                   <asp:BoundField DataField="designation" ControlStyle-CssClass ="normalTextSmaller" HeaderStyle-CssClass ="grid-header"  SortExpression =designation HeaderText="Designation"/>                        
                   <asp:BoundField DataField="branchname" HeaderStyle-CssClass ="grid-header"  ControlStyle-CssClass ="normalTextSmaller"  SortExpression =branchname HeaderText="Branch"/>                        
                                        
            <asp:templatefield headertext="State"  HeaderStyle-CssClass ="grid-header" Visible ="false" >
            <itemtemplate>
           <asp:Label id="lblisaterminate" runat ="server"  Text='<%#Eval("isapprovedterminate")%>'></asp:Label>
             <asp:Label id="lblisterminate" runat ="server"  Text='<%#Eval("isterminate")%>'></asp:Label>
             <asp:Label id="lblrej" runat ="server"  Text='<%#Eval("isterminatereject")%>'></asp:Label>
             <asp:Label id="lblapp" runat ="server"  Text='<%#Eval("isapproved")%>'></asp:Label>
            </itemtemplate>
            </asp:templatefield> 
         
                
                </Columns>
                
              </asp:GridView>
            
            </td></tr> 
            <tr>
            <td  width =100%  valign =bottom >
            <table cellspacing="0" cellpadding="0" border="0" width="100%">
                <tr>
                               
                     <td width ="100%">
                             <BA:PagePosition ID="PagePosition" Visible="True" runat="server"  />
                     </td>
                      </tr>
                </table>
            </td>
        </tr>
            <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lbsms" Font-Italic =true   EnableViewState=false Font-Bold=true Font-Size="small" runat="server" ></asp:Label></td>
        </tr>
             </table>
             </td>
             <td width="50%" valign="top">
               
            <asp:FormView ID="EmployeeFormView"
                DataKeyNames="employeeid"     
                Gridlines="Both"   
                RunAt="server">
                        

                <EditItemTemplate>
                  <table width="100%" >
                  <tr>
                 <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
                </tr>
                   <tr><td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span></td>
                        <td> 
                        <asp:Label runat ="server"  ID="lblbranchid"  Visible="false" Text ='<%# Bind("branchid") %>'></asp:Label>
                        <asp:dropdownlist ID="ddlbr" Runat="server"   CssClass="fr2" DataTextField="branchname" DataValueField="branchid"></asp:dropdownlist>
                        <asp:RangeValidator ID="Rngddlbranch" runat="server" ControlToValidate="ddlbr"
                    MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select branch " Type="integer"
                    Display="Dynamic" CssClass="normalTextSmaller"></asp:RangeValidator>
                    <asp:Label ID="lbltxtbranch" runat =server CssClass="normalTextSmaller" Visible=false   Text='<%#Bind("branchname")%>'></asp:Label>
                        </td></tr>
                    <tr>
                     <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Employee Code </span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtemployeecode" Text='<%# Bind("employeecode") %>' runat="server" MaxLength="10" CssClass="fr2"></asp:TextBox>
                 <asp:Label ID="lblemployeecode" runat =server CssClass="normalTextSmaller" Visible=false   Text='<%#Bind("employeecode")%>'></asp:Label>
                </td>
                
                
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">First Name <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtfname"  Text='<%# Bind("firstname") %>' runat="server" MaxLength="50" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator2" runat="server" ControlToValidate="txtfname"
                    ErrorMessage="Please enter Employee First Name" Display="Dynamic" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
            <asp:Label ID="lblfirstname" runat =server CssClass="normalTextSmaller" Visible=false   Text='<%#Bind("firstname")%>'></asp:Label> 
            </td>            
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Middle Name <font color="red"><b></b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmname" runat="server"  Text='<%# Bind("mname") %>' MaxLength="50" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator
                    ID="rfvfname" runat="server" ControlToValidate="txtfname" ErrorMessage=" Please enter Employee Middle Name"
                    Display="Dynamic" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                    <asp:Label ID="lblmname" runat =server CssClass="normalTextSmaller" Visible=false   Text='<%#Bind("mname")%>'></asp:Label> 
                    </td>
                    
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Last Name <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtlname" runat="server"   Text='<%# Bind("lname") %>' MaxLength="50" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator3" runat="server" ControlToValidate="txtlname"
                    ErrorMessage=" Please enter Employee Last Name" Display="Dynamic" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                     <asp:Label ID="lbllname" runat =server CssClass="normalTextSmaller" Visible=false   Text='<%#Bind("lname")%>'></asp:Label> 
            </td>
            </tr>
            <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Designation <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
            <asp:Label Visible ="false" ID="lblparentid" runat ="server"  Text ='<%#Bind("parentid") %>'></asp:Label>
                <asp:DropDownList ID="ddldes" runat="server" AutoPostBack ="true"  DataValueField="employeetypeid" DataTextField="employeetype"
                       OnSelectedIndexChanged ="ddldes_SelectedIndexChanged"  CssClass="fr2">
                </asp:DropDownList>
               
                <asp:RangeValidator ID="rvhu" MinimumValue="1" MaximumValue="9999999"
                    runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please select Designation"
                    ControlToValidate="ddldes"></asp:RangeValidator>
                    <asp:Label ID="lbldesignation" runat =server CssClass="normalTextSmaller"  Visible =false text ='<%#Bind("employeetype")%>'></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Sub Designation <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" >
             <asp:Label Visible ="false" ID="lblemployeetypeid" runat ="server"  Text ='<%#Bind("employeetypeid") %>'></asp:Label>
                <asp:DropDownList ID="ddldesig" runat="server" DataValueField="employeetypeid" DataTextField="employeetype" 
                    CssClass="fr2">
                </asp:DropDownList>
                
                <asp:RangeValidator ID="Rangevalidator1" MinimumValue="1" MaximumValue="9999999"
                    runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please select Designation"
                    ControlToValidate="ddldesig"></asp:RangeValidator>
                    <asp:Label ID="lblsubdesg" runat =server CssClass="normalTextSmaller" Visible =false text ='<%#Bind("employeetype")%>'></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Status <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
            <asp:Label Visible ="false" ID="lblstatusid" runat ="server"  Text ='<%#Bind("statusid") %>'></asp:Label>
                <asp:DropDownList ID="ddlstat" runat="server" CssClass="fr2" DataTextField="statusname"
                    DataValueField="statusid" Enabled="False">
                </asp:DropDownList>
                
                <asp:RangeValidator ID="rngddlstatus" MinimumValue="1" MaximumValue="9999999" runat="server"
                    CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please select Status"
                    ControlToValidate="ddlstat"></asp:RangeValidator>
                    <asp:Label ID="lbstatus" runat =server  CssClass="normalTextSmaller" Visible =false ></asp:Label>
                    </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Personal Telephone No<font color="red"><b></b></font></span>
            </td>
            <td valign="top" >
                <asp:TextBox ID="txtpersonalno" Text='<%# Bind("personalno") %>'  runat="server" MaxLength="25" CssClass="fr2"></asp:TextBox></td>
                <asp:Label ID="lblpersonalno" runat =server  CssClass="normalTextSmaller" Visible =false text ='<%#Bind("personalno")%>'></asp:Label>
                
            <tr>
         <tr>
            <td valign="top" align="left" width="25%">
                <asp:Label ID="Label1" runat="server" CssClass="normalTextSmallerBold" Text="Date of Joining"></asp:Label><span
                    class="normalTextSmallerBold"><font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtdateofjoin" runat="server" Text= '<%#GetDate(DataBinder.Eval(Container,"DataItem.dateofjoin"))%>' CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator4" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter Date of Join" ControlToValidate="txtdateofjoin"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper Date of Join Ex. 01/02/2005"
                        ControlToValidate="txtdateofjoin" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                        <asp:Label ID="lbldatejoin" runat =server CssClass="normalTextSmaller"  Visible =false text ='<%#GetDate(DataBinder.Eval(Container,"DataItem.dateofjoin"))%>'></asp:Label>
                        </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <asp:Label ID="lblstatusdate" runat="server" CssClass="normalTextSmallerBold" Text="Date of Birth"></asp:Label><span
                    class="normalTextSmallerBold"><font color="red"><b>*</b></font></span></td>
            <td valign="top" >
                <asp:TextBox ID="txtdateofbirth"  Text='<%#GetDate(DataBinder.Eval(Container,"DataItem.dateofbirth"))%>' runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator26" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter Date of Birth" ControlToValidate="txtdateofbirth"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="revsdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper Date of Birth Ex. 01/02/2005"
                        ControlToValidate="txtdateofbirth" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                        <asp:Label ID="lbldatebirth" runat =server  CssClass="normalTextSmaller" Visible =false text ='<%#GetDate(DataBinder.Eval(Container,"DataItem.dateofbirth"))%>'></asp:Label>
                        </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks</span></td>
            <td valign="top" bgcolor="#eeeeee" >
                <asp:TextBox ID="txtremarks" runat="server"  Text='<%# Bind("remarks") %>' MaxLength="250" CssClass="fr2" TextMode="MultiLine"
                    Rows='4' Width='300'></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" >
                <asp:TextBox ID="txtmodifiedby" runat="server"  MaxLength="40" CssClass="fr2" Enabled="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Modified On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedon" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:TextBox></td>
        </tr>
               <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Visible="False"
                        Text="Please select Product Name"></asp:Label></font></td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">
                            &nbsp;</td>
                        <td valign="top" align="left">
                        <asp:Button  ID="btnsubmit"  runat ="server"   Text ="Submit" CommandName ="Submit"/>&nbsp;
                            
                        <asp:Button ID="lbapprove" Text='Approve' runat="server"  CommandName="Approve" >
                            </asp:Button>
                         <asp:Button ID="btnreject" Text='Reject' runat="server"  CommandName="Reject" />
                            <input onclick="cancelme('../../../default.aspx')" type="button" value="Cancel">
                            
                            <%--<input type="button" value="Cancel" runat="server" accesskey="c" id="btnclose" onclick ="Close();">--%></td>
                        <td>
                            &nbsp;</td>
                    </tr>
                </table>
            </td>
        </tr>
        
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span>&nbsp;</td>
        </tr>
                  </table>                 
                </EditItemTemplate>
                

                
                 </asp:FormView>
                           
              

              </td> 
            
                
          </tr>
            
        </table>
     <tr>
           
        </tr>
       <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" Font-Italic =true  Font-Bold =true Font-Size="small" runat="server"  EnableViewState =false ></asp:Label></td>
        </tr>
        
    </table>
  

</asp:Content>

