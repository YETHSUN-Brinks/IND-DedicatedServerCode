
<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="CheckInMutiple.aspx.vb" Inherits="BASS.CheckInMutiple" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">

<script language="javascript">

 function SelectAll(chkVal, idVal,conName) 
    //(this.checked,this.id,'ChkStop')///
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
	   	   	
///////////////////////////////////////////////////////////////////////////////////////
	   	   	
function getconfirmLogin(chkVal, idVal,conName)
	{	var count = 0;
        var conlength = conName.length;
		var frm = document.forms[0];
				
						for (i=0; i<frm.length; i++) {
								if (idVal.indexOf (idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {

								    if (frm.elements[i].checked == true) {																		    
											count = count + 1; 									
										 } 
										
									 } 
							} 	
	
	if (count > 0)
	    {
		if (confirm("Do you want to Checkin the Selected Employees ?")==true)
			return true;
		else 
	     	return false;
	     }
	     else
	     {
	        alert("Please Select atleast one Employee");
	        return false;
	     }
	 }
///////////////////////////////////////////////////////////////////////////////////////
		 function isValidTime(txthotime)
            {
             
                //var obj = document.getElementById(txthotime)                
	            //alert(obj.value);
               // var timeExpression = /([01]?[0-9]|[2][0-3])(:[0-5][0-9])/
               var obj = txthotime                
                 var timeExpression = /^([01]?[0-9]|[2][0-3])(:)([0-5][0-9])?$/
                if (obj.value != '')          
                {
                    if (obj.value.search(timeExpression)==-1)
                    {
                        obj.focus();
                        alert("Please Enter Proper Time.");
                        return false;
                    }
                    return true;
                }
                else
                {
                        obj.focus();
                        alert("Please Enter Proper Time.");
                        return false
                }
                return true;
                
            }

///////////////////////////////////////////////////////////////////////////////////////
	 function isValidDate(txthodate)
            {
                
//                var obj = document.getElementById(txthodate)
                var obj = txthodate
                                
//                alert("asas");
//                alert(obj);
//              var dateExpression = /^([0-9]){2}(\/|-){1}([0-9]){2}(\/|-)([0-9]){4}$/;
                var dateExpression = /^([0-9]){2}(\/){1}([0-9]){2}(\/)([0-9]){4}$/;


                ///             /^((((0?[1-9]|[12]\d|3[01])[\.\-\/](0?[13578]|1[02])[\.\-\/]((1[6-9]|[2-9]\d)?\d{2}))|((0?[1-9]|[12]\d|30)[\.\-\/](0?[13456789]|1[012])[\.\-\/]((1[6-9]|[2-9]\d)?\d{2}))|((0?[1-9]|1\d|2[0-8])[\.\-\/]0?2[\.\-\/]((1[6-9]|[2-9]\d)?\d{2}))|(29[\.\-\/]0?2[\.\-\/]((1[6-9]|[2-9]\d)?(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)|00)))|(((0[1-9]|[12]\d|3[01])(0[13578]|1[02])((1[6-9]|[2-9]\d)?\d{2}))|((0[1-9]|[12]\d|30)(0[13456789]|1[012])((1[6-9]|[2-9]\d)?\d{2}))|((0[1-9]|1\d|2[0-8])02((1[6-9]|[2-9]\d)?\d{2}))|(2902((1[6-9]|[2-9]\d)?(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)|00))))$/;
                              ////   /(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))/
                if (obj.value != '')          
                {
                  
                    if (obj.value.search(dateExpression)==-1)
                    {
                        obj.focus();
                        alert("Please enter proper date Ex. DD/MM/YYYY.");
                        return false;
                    }
                    return true;
                 }
                    else
                {
                        obj.focus();
                        alert("Please enter proper date Ex. DD/MM/YYYY");
                        return false;
                } 
                return true;            
            }
///////////////////////////////////////////////////////////////////////////////////////            
  
       function TestString(S) {
		return /^([01]?[0-9]|[2][0-3])(:)([0-5][0-9])?$/.test(S)
		}
///////////////////////////////////////////////////////////////////////////////////////                       

   function getDateTimeValidation(ObjFirstDt, ObjFirstTm, ObjSecDt, ObjSecTm, objMsgOne, objMsg) {
   
            //alert(ObjFirstDt.value +"::"+ ObjFirstTm.value +"::"+ ObjSecDt.value +"::"+ObjSecTm.value)
                       
            
              if (isValidTime(ObjSecTm) == false) 
                {   
                 
                     return false;
                }
//                
                if (isValidDate(ObjSecDt) == false) 
                {
                     return false;
                }
//                

            if ((ObjFirstDt != "") && (ObjFirstTm != "") && (ObjSecDt.value != "") && (ObjSecTm.value != ""))
             {                       
                var objDate = ObjFirstDt;
                var objtime = ObjFirstTm;
                var objsDate = objDate.split('/');
                var objsTime = objtime.split(':');
                var objmyDate = new Date(objsDate[2], (objsDate[1] - 1), objsDate[0])
                objmyDate.setHours(objsTime[0], objsTime[1]);
                var txtDate = ObjSecDt.value;
                var txttime = ObjSecTm.value;
                var sDate = txtDate.split('/');
                var sTime = txttime.split(':');
                var myDate = new Date(sDate[2], (sDate[1] - 1), sDate[0])
                myDate.setHours(sTime[0], sTime[1]);
                    
               
                if (myDate < objmyDate) {
                    alert(objMsgOne + " time should be greater than or equal to " + objMsg + " Date and Time.");
                    ObjSecDt.focus(); 
                    return false;
                }
            }

//            if (Page_ClientValidate() == true) {
//                return true;
//            } else {
//                return false;
//            }
//            return true;
        }

//-->
</script>


   <%-- <table>
        <tr>
            <td>
            <%--<asp:Label ID  ="Label" runat="server" Font-Size="Medium" Text="Check in Users"></asp:Label>--%>
    <%--        <font face="arial" size="1">Check in Users</font>
                &nbsp;
            </td>
        </tr>
    </table>--%>
    
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;e-Routing</font>
            <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;Timesheet</font>
            <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;Check In</font>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
<table class="tan-border"  cellspacing="0" cellpadding="0" width="100%" border="0">
<tr>
<td>

    <table>
        <tr>
            <td width="25%">
                &nbsp;
            </td>
            <td valign="top" align="left" width="8%">                
                <asp:Button ID="BtnLogin"  Visible="false" Text="Check In Users" runat="server" />
            </td>
            <td valign="top" align="left" width="8%">                
                    <asp:Button ID="BtnLogout" Text="Check Out Users" runat="server" />
            </td>
            <td valign="top" align="left" width="10%">                
                <asp:Button ID="BtnCancel" Text="Cancel " runat="server" />
            </td>
            <td valign="top" align="left" width="15%">                
                 <asp:Button ID="BtnHome" Text="Home " runat="server"  />
            </td>
            <td width="34%">
            </td>
        </tr>
    </table>
   
    <table cellspacing="2"   cellpadding="2"  width="100%" border="0">
        <tr>
            <td class="smlheading" valign="top" width="25%">
                Employee Name
            </td>
            <%--<td class="smlheading" valign="top" width="16%">
                Middel Name
            </td>
            <td class="smlheading" valign="top" width="16%">
                Last Name
            </td>--%>
           
            <td class="smlheading" valign="top" width="30%">
                Branch
            </td>
            <td class="smlheading" valign="top" width="25%">
                Designation
            </td>
            
            <td width="20%">
                <asp:Label ID="lblsearch" Visible="False" runat="server"></asp:Label>&nbsp;
            </td>
        </tr>
        <tr>
            <td valign="top" width="25%">
                <asp:TextBox ID="Textfname" runat="server" CssClass="fr2"></asp:TextBox>
            </td>
            <%--<td valign="top" width="16%">
                <asp:TextBox ID="Textmname" runat="server" CssClass="fr2"></asp:TextBox>
            </td>
            <td valign="top" width="16%">
                <asp:TextBox ID="Textlname" runat="server" CssClass="fr2"></asp:TextBox>
            </td>--%>
            
            
            <td valign="top" width="30%">
            <asp:DropDownList DataValueField ="branchid" DataTextField ="branchname"  runat ="server" ID="drbranch"></asp:DropDownList>
               
            </td>
            <td valign="top" width="25%">
                <asp:DropDownList DataValueField ="employeetypeid" DataTextField ="employeetype" runat ="server" ID="drrole"></asp:DropDownList>
            </td>
            <td width="20%">
               <asp:ImageButton ID="ibsearch" AccessKey="S"  runat="server" AlternateText="Search"
                    ImageUrl="~/Images/search1.gif"></asp:ImageButton>
            </td>
        </tr>
    </table>
   
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
     <tr>
            <td valign="top" bgcolor="#000000" colspan="2" height="1">
                <img height="1" src="../Images/0x0.GIF" border="0"></td>
        </tr>
    <tr>
    <td valign="top" bgcolor="#ffffff" colspan="2" height="300">
        <asp:DataList ID="dlbc" DataKeyField="employeeid" runat="server" Width="100%" HeaderStyle-ForeColor="#ffffff"
            HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" BorderStyle="None"
            CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderColor="#ffffff">
            <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
            <AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
            <HeaderTemplate>
                <table cellspacing="2" cellpadding="1" border="0" width="100%">
                    <tr>
                        <td width="20%" valign="top" align="left">
                            <asp:LinkButton ID="lnkfullname"  OnClick="SortMe" runat="server" Text='Employee Name' CommandArgument="ImgFullname"
                                CommandName="fullname"></asp:LinkButton>
                            <asp:ImageButton ID="ImgFullname"  runat="server" AlternateText="Sort" 
                                Visible="false"  CausesValidation="False" >
                            </asp:ImageButton>
                        </td>
                        <td width="20%" valign="top" align="left">
                            <asp:LinkButton ID="LnkBranch" OnClick="SortMe" runat="server" Text='Branch' CommandArgument="ImgBranch"
                                CommandName="branchname"></asp:LinkButton>
                            <asp:ImageButton ID="ImgBranch" runat="server" AlternateText="Sort" 
                                Visible="false" CommandArgument="ImgStatus"  CausesValidation="False" CommandName="branchname">
                            </asp:ImageButton>
                        </td>
                        <td width="13%" valign="top" align="left">
                            <asp:LinkButton ID="Lnkemployeetype"  OnClick="SortMe" runat="server" Text='Designation' CommandArgument="Imgemployeetype"
                                CommandName="employeetype"></asp:LinkButton>
                            <asp:ImageButton ID="Imgemployeetype" runat="server" AlternateText="Sort"
                                Visible="false" CommandArgument="Imgemployeetype" CausesValidation="False" CommandName="employeetype">
                            </asp:ImageButton>
                        </td>
                        
                        <td width="17%" valign="top" align="left">
                            <asp:LinkButton ID="LnkCheckoutdatetime"  OnClick="SortMe" runat="server" Text='Last Check Out' CommandArgument="ImgCheckoutdatetime"
                                CommandName="Checkoutdatetime"></asp:LinkButton>
                            <asp:ImageButton ID="ImgCheckoutdatetime" runat="server" AlternateText="Sort"
                                Visible="false" CommandArgument="Imgemployeetype" CausesValidation="False" CommandName="Checkoutdatetime">
                            </asp:ImageButton>
                        </td>
                        
                        <td width="20%" valign="top" align="left">                            
                                <asp:Label ID= "LnkInDate" runat="server"  Font-Size="Smaller" Text='Check In Time' ></asp:Label>                            
                        </td>
                        
                        <td width="5%" valign="top" align="left">
                            <asp:CheckBox ID="ChkSelectAll" runat="server"  
                           ToolTip = "Select All" onclick="javascript:SelectAll(this.checked,this.id,'Chklogin');"> </asp:CheckBox>
                        </td>
                    </tr>
                </table>
            </HeaderTemplate>
            <ItemTemplate>
                <table cellspacing="2" cellpadding="1" border="0" width="100%">
                    <tr>
                        <td valign="top" width="20%" align="left">
                            <%--<asp:LinkButton ID="lbgan1" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.fullname")%>'
                                CommandName='select'>
                            </asp:LinkButton>--%>
                            <asp:Label ID ="lbllogin" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.fullname")%>'
                                CommandName='st'></asp:Label>
                            <asp:LinkButton ID="Userid" CssClass="normalTextSmaller"  Visible="false" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.employeeid")%>'
                                CommandName='select'>
                            </asp:LinkButton>
                        </td>
                        <td valign="top" width="20%" align="left">
                            <%--<asp:LinkButton ID="LinkButton5" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.branch")%>'
                                CommandName='select'></asp:LinkButton>--%>
                            <asp:Label ID ="Label1" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.branchname")%>'
                                CommandName='st'></asp:Label>
                        </td>
                        <td valign="top" width="13%" align="left">
                            <asp:Label ID ="Label2" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.employeetype")%>'
                                CommandName='st'></asp:Label>                                
                        </td>
                        
                        <td valign="top" width="17%" align="left">
                            <asp:Label ID ="LblCheckoutdatetime" CssClass="normalTextSmaller" runat="server"  Visible="false"
                            Text='<%#DataBinder.Eval(Container,"DataItem.Checkoutdatetime")%>' CommandName='st'></asp:Label>                                
                            <asp:Label ID="lbllogindatetimedisplay" runat="server" CssClass="normalTextSmaller "
                                Text='<%# getdate1(DataBinder.Eval(Container,"DataItem.Checkoutdatetime"))%>'></asp:Label>
                        </td>
                        
                        <td valign="top" width="20%" align="left">                        
                          <asp:TextBox runat ="server" ID ="currtime" Width ="25%" Text ='<%#gettime()%>' ></asp:TextBox>   
                          <asp:TextBox runat ="server" ID ="currdate" Width ="50%" Text ='<%#getdate()%>' ></asp:TextBox>
                        </td>
                        
                        <td valign="top" width="5%" align="left">
                            <asp:CheckBox ID="Chklogin" runat="server" />
                            <%--<asp:CheckBox ID="Chkallbranch" runat="server"  CssClass="normalTextSmallerBold" Visible='<%#Session("IsDeleteAllowed")%>'
                           ToolTip = "Select All" onclick="javascript:SelectAll(this.checked,this.id,'ChkStop');"> </asp:CheckBox>--%>
                        </td>
                    </tr>
                </table>
            </ItemTemplate>
        </asp:DataList>
        </td>
        </tr>
    </table>
    
     <table cellspacing="0" cellpadding="0" border="0" width="100%">
        <tr>
            <td width="10%" colspan="5">
                &nbsp;
            </td>
            <td width="60%">
                <asp:Label ID="lblpagecount" runat="server" CssClass="normalTextSmaller"></asp:Label>
            </td>
            <td width="40%" align="right">
                <%--<asp:HyperLink ID="lbprev" runat="server" CssClass="normalTextSmaller" Text='&lt'></asp:HyperLink>--%>
                <%--<asp:HyperLink ID="lbnext" runat="server" CssClass="normalTextSmaller" Text='&gt'></asp:HyperLink>--%>
                <asp:DropDownList ID="ddlpages" runat="server" AutoPostBack="True">    </asp:DropDownList>
            </td>
        </tr>
    </table>
    
    <table>
        <tr>
            <td width="25%">
                &nbsp;
            </td>
            <td valign="top" align="left" width="8%">
                <%--<input id="lbsubmit" accesskey="s" type="submit" value="Login" name="lbsubmit" runat="server">--%>
                <%--<asp:Button ID="BtnLogin1"  Text = "Login"runat="server" />--%>
                <asp:Button ID="BtnLoginUser" Text="Check In" runat="server" />
            </td>
            <td valign="top" align="left" width="15%">
                <%--<input id="lbSave" accesskey="e" type="submit" value="Log In &amp; Exit" name="lbSave"
                    runat="server">--%>
                    <%--<asp:Button ID="BtnLoginExit"  Text = "Login & Exit"runat="server" />--%>
                    <asp:Button ID="BtnLoginExitUser" Text="Check In & Exit" runat="server" />
            <td valign="top" align="left" width="15%">
                <%--<input id="btnclose" runat="server" accesskey="c" type="button" value="Cancel">--%>
                <%--<asp:Button ID="BtnCancel1"  Text = "Cancel"runat="server" />--%>
                <asp:Button ID="BtnCancel1"  Visible="false" Text="Cancel" runat="server" />
            </td>
            <td width="42%">
            </td>
        </tr>    
    </table>    
        <table width="90%">
         <tr>
            <td align="left"  width="95%">        
            <asp:Label ID ="LblLogin" Text="Check In User" Visible="false" Font-Bold="true"  Font-Size="Smaller" CssClass="normalTextSmaller" runat="server"></asp:Label>        
            <asp:Label ID ="LblLogOut" Visible="false" Text="Following users are all ready Check In " Font-Bold="true"  Font-Size="Smaller"   CssClass="normalTextSmaller" runat="server"></asp:Label>        
            </td>
            <td align="left"  >        
            <asp:Label ID ="LblLoginUser" Text=""  Visible="false" Font-Bold="true" Font-Size="Smaller" CssClass="normalTextSmaller" runat="server"></asp:Label>        
            </td>
            </tr>
            <tr >
            <td align="left" width="95%">        
            <%--<asp:Label ID ="LblLogOut" Visible="false" Text="All Ready Check User" Font-Bold="true"  Font-Size="Smaller"   CssClass="normalTextSmaller" runat="server"></asp:Label>        --%>
            <asp:Label ID ="LblLogOutUser" Visible="false"  ForeColor="red" Font-Bold="true" Text="" Font-Size="Smaller" CssClass="normalTextSmaller" runat="server"></asp:Label>        
            </td>
            <td align="left" >        
            <%--<asp:Label ID ="LblLogOutUser" Visible="false"  ForeColor="red" Font-Bold="true" Text="" Font-Size="Smaller" CssClass="normalTextSmaller" runat="server"></asp:Label>--%>        
            </td>
            </tr>
        </table>
    <asp:Label ID="LblUsersId" Visible="false" Text="" CssClass="normalTextSmaller" runat="server"></asp:Label>
        </td>
</tr>
<tr>
<td>
<asp:Label ID="Label4" runat="server"  CssClass="normalTextSmaller"  ForeColor="red" Text="* "></asp:Label>
<asp:Label ID="LblFooter" runat="server"  CssClass="normalTextSmaller"  Font-Bold="true" Text="Search : ALT+S"></asp:Label>
</td>
</tr>
</table>
</asp:Content>
