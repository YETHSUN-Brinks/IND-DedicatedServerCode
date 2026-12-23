<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="CheckOutMultiple.aspx.vb" Inherits="BASS.CheckOutMultiple" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
   <%-- <table>
        <tr>
            <td>
                <font face="arial" size="1">CHECK IN FOLLOWING USER</font>
            </td>--%>
            <%--<td>
                These User are Logged in &nbsp;
                <tr>
                    <asp:CheckBox ID="id1" runat="server" />
                    Rahul &nbsp;</tr>
                <tr>
                    <asp:CheckBox ID="CheckBox1" runat="server" />
                    Bipin &nbsp;</tr>
                <tr>
                    <asp:CheckBox ID="CheckBox2" runat="server" />
                    Chetan &nbsp;</tr>
                <tr>
                    <asp:CheckBox ID="CheckBox3" runat="server" />
                    Anand &nbsp;</tr>
                <tr>
                    <asp:CheckBox ID="CheckBox4" runat="server" />
                    Santosh &nbsp;</tr>
            </td>--%>
       <%-- </tr>
    </table>--%>
    
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;e-Routing</font>
            <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;Timesheet</font>
            <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;Check Out</font>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">

    <script language="javascript" type="text/javascript">

        //    function SelectAll(CheckBoxControl, DGName) {
        //        if (CheckBoxControl.checked == true) {
        //            var i;
        //            for (i = 0; i < document.forms[0].elements.length; i++) {
        //                if ((document.forms[0].elements[i].type == 'checkbox') && (document.forms[0].elements[i].name.indexOf(DGName) > -1)) {
        //                    document.forms[0].elements[i].checked = true;
        //                }
        //            }
        //        }
        //        else {
        //            var i;
        //            for (i = 0; i < document.forms[0].elements.length; i++) {
        //                if ((document.forms[0].elements[i].type == 'checkbox') && (document.forms[0].elements[i].name.indexOf(DGName) > -1)) {
        //                    document.forms[0].elements[i].checked = false;
        //                }
        //            }
        //        }
        //    }
        function SelectAll(chkVal, idVal, conName)
        //(this.checked,this.id,'ChkStop')
        {
            var conlength = conName.length;
            var frm = document.forms[0];
            if (idVal.indexOf('conName') != -1 && chkVal == true)
                alert(5);
            for (i = 0; i < frm.length; i++) {
                if (idVal.indexOf(idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {
                    if (chkVal == true) {
                        frm.elements[i].checked = true;
                    }
                    else {
                        frm.elements[i].checked = false;
                    }
                }
            }
        }


        function getconfirmLogin(chkVal, idVal, conName, conName1)
        // return getconfirmLogin(this.checked,this.id,'Chklogin','currdate')
        {
            var count = 0;
            var conlength = conName.length;
            var frm = document.forms[0];

            for (i = 0; i < frm.length; i++) {
                if (idVal.indexOf(idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {

                    if (frm.elements[i].checked == true) {
                        count = count + 1;
                        //frm.elements[i].name.indexOf(conName)
                        //											if (isValidDate(frm.elements[i].name.indexOf(conName1)) == false)
                        //			                                            {
                        //			                                            return false ;
                        //			                                            }											
                    }

                }
            }

            if (count > 0) {
                if (confirm("Do you want to Checkout the Selected Employees ?") == true)
                    return true;
                else
                    return false;
            }
            else {
                alert("Please Select atleast one Employee");
                return false;
            }
        }



//        function getDateTimeValidation(ObjFirstDt, ObjFirstTm, ObjSecDt, ObjSecTm, objMsgOne, objMsg) 
//        {
//            //        if ((ObjFirstDt.value != "") && (ObjFirstTm.value != "") && (ObjSecDt.value != "") && (ObjSecTm.value != "")) {
//            if ((ObjFirstDt != "") && (ObjFirstTm != "") && (ObjSecDt.value != "") && (ObjSecTm.value != "")) 
//            {

//                var objDate = ObjFirstDt;
//                var objtime = ObjFirstTm;
//                var objsDate = objDate.split('/');
//                var objsTime = objtime.split(':');
//                var objmyDate = new Date(objsDate[2], (objsDate[1] - 1), objsDate[0])
//                objmyDate.setHours(objsTime[0], objsTime[1]);

//                var txtDate = ObjSecDt;
//                var txttime = ObjSecTm;
//                var sDate = txtDate.split('/');
//                var sTime = txttime.split(':');
//                var myDate = new Date(sDate[2], (sDate[1] - 1), sDate[0])
//                myDate.setHours(sTime[0], sTime[1]);
//                alert(myDate);
//                alert(objmyDate);
//                if (myDate < objmyDate) 
//                {
//                    alert(objMsgOne + " Date and Time should not be less then " + objMsg + " Date and Time.");
//                    return false;
//                }
//            }
//            
////            if (Page_ClientValidate() == true) {
////                return true;
////            } else {
////                return false;
////            }
////            return true;
//            
//            
//        }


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

            if ((ObjFirstDt != "") && (ObjFirstTm != "") && (ObjSecDt.value != "") && (ObjSecTm.value != "")) {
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
                //alert(myDate +" < "+ objmyDate)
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
		if (confirm("Do you want to Checkout the Selected Employees ?")==true)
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
    
    
    
    
    
    


function BtnLoginExitUser_onclick() {

}

    </script>
<table class="tan-border" cellspacing="0" cellpadding="0" width="100%" border="0">
<tr>
<td>

    <table>
        <tr>
            <td width="25%">
                &nbsp;
            </td>
            <td valign="top" align="left" width="8%">
                <%--<input id="Submit1" accesskey="s" type="submit" value="Log In  Multiple" name="lbsubmit"
                  onclick ="callmethod()"    runat="server" >--%>
                <asp:Button ID="BtnLogin" Text="Check in Users" runat="server" />
            </td>
            <td valign="top" align="left" width="8%">
                <%--<input id="Submit1" accesskey="s" type="submit" value="Logout Users" name="lbsubmit"
                    runat="server">--%>
                <asp:Button ID="BtnLogout"  Visible="false" Text="Checkout Users" runat="server" />
                <asp:Button ID="BtnCancel" Text="Cancel " runat="server" />
            </td>
            <td valign="top" align="left" width="10%">
                <%--<input id="Submit2" accesskey="e" type="submit" value="Cancel " name="lbSave" runat="server">--%>
                <asp:Button ID="BtnHome" Text="Home " runat="server" />
            </td>
            <td valign="top" align="left" width="15%">
                <%--<input id="Btn" runat="server" accesskey="c" type="button" value="Home">--%>
                
            </td>
            <td width="34%">
                &nbsp;
            </td>
        </tr>
    </table>
    <%-- <tr>
        <td valign="top" bgcolor="#ffffff" colspan="2" height="1">
            <img height="1" src="../../images/0x0.gif" border="0">
        </td>
    </tr>
    <tr>
        <td valign="top" bgcolor="#000000" colspan="2" height="1">
            <img height="1" src="../../images/0x0.gif" border="0">
        </td>
    </tr>--%>
    <table cellspacing="2" cellpadding="0" width="100%" border="0">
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
                <asp:DropDownList DataValueField="branchid" DataTextField="branchname" runat="server"
                    ID="drbranch">
                </asp:DropDownList>
            </td>
            <td valign="top" width="25%">
                <asp:DropDownList DataValueField="employeetypeid" DataTextField="employeetype" runat="server"
                    ID="drrole">
                </asp:DropDownList>
              </td>
            <td width="20%">
                <asp:ImageButton ID="ibsearch" AccessKey="S" runat="server" AlternateText="Search"
                    ImageUrl="~/Images/search1.gif" Style="height: 18px"></asp:ImageButton>
            </td>
        </tr>
    </table>
    <%-- <tr>
        <td valign="top" bgcolor="#ffffff" colspan="2" height="1">
            <img height="1" src="../../images/0x0.gif" border="0">
        </td>
    </tr>
    <tr>
        <td valign="top" bgcolor="#000000" colspan="2" height="1">
            <img height="1" src="../../images/0x0.gif" border="0">
        </td>
    </tr>--%>

    <table cellspacing="0" cellpadding="0" width="100%" border="0">
    <tr>
            <td valign="top" bgcolor="#000000" colspan="2" height="1">
                <img height="1" src="../Images/0x0.GIF" border="0"></td>
        </tr>
    <tr valign="top" bgcolor="#ffffff" colspan="2" height="300">
    <td>
    
        <asp:DataList ID="dlbc" runat="server" Width="100%" HeaderStyle-ForeColor="#ffffff"
            HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" BorderStyle="None"
            CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderColor="#ffffff">
            <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
            <AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
            <HeaderTemplate>
                <table cellspacing="2" cellpadding="1" border="0" width="100%">
                    <tr>
                        <td width="15%" valign="top">
                            <asp:LinkButton ID="lbGAN" runat="server" OnClick="SortMe" Text='Employee Name' CommandArgument="ibGAN"
                                CommandName="fname"></asp:LinkButton>
                            <asp:ImageButton ID="ibGAN" runat="server" AlternateText="Sort" Visible="false" CommandArgument="ibGAN"
                                CausesValidation="False" CommandName="fname"></asp:ImageButton>
                        </td>
                        <td width="15%" valign="top">
                            <asp:LinkButton ID="LinkButton1" OnClick="SortMe" runat="server" Text='Checked In By'
                                CommandArgument="ibGAN1" CommandName="checkinempname"></asp:LinkButton>
                            <asp:ImageButton ID="ibGAN1" runat="server" AlternateText="Sort" Visible="false"
                                CommandArgument="ibGAN1" CausesValidation="False" CommandName="checkinempname">
                            </asp:ImageButton>
                            
                        </td>
                        <td width="15%" valign="top">
                            <asp:LinkButton ID="LinkButton3" OnClick="SortMe" runat="server" Text='Designation' CommandArgument="ibGAN2"
                                CommandName="employeetype"></asp:LinkButton>
                            <asp:ImageButton ID="ibGAN2" runat="server" AlternateText="Sort" Visible="false"
                                CommandArgument="ibGAN2" CausesValidation="False" CommandName="employeetype">
                            </asp:ImageButton>
                        </td>
                        <td width="15%" valign="top">
                            <asp:LinkButton ID="LinkButton4" OnClick="SortMe" runat="server" Text='Branch' CommandArgument="ibGAN3"
                                CommandName="branchname"></asp:LinkButton>
                            <asp:ImageButton ID="ibGAN3" runat="server" AlternateText="Sort" Visible="false"
                                CommandArgument="ibGAN3" CausesValidation="False" CommandName="branchname"></asp:ImageButton>
                        </td>
                        <td width="17%" valign="top">
                            <asp:LinkButton ID="LinkButton2" OnClick="SortMe" runat="server" Text='Check In Time'
                                CommandArgument="ibGAN4" CommandName="Checkindatetime"></asp:LinkButton>
                            <asp:ImageButton ID="ibGAN4" runat="server" AlternateText="Sort" Visible="false"
                                CommandArgument="ibGAN4" CausesValidation="False" CommandName="Checkindatetime">
                            </asp:ImageButton>
                        </td>
                        <td width="18%" valign="top">
                            <%--<asp:LinkButton ID="LinkButton6"  runat="server" Text='Check Out Time'
                                CommandArgument="ibGAN5" CommandName="FirstName"></asp:LinkButton>--%>
                                <asp:Label ID="Label6" Font-Size="Smaller" runat="server" Text='Check Out Time'></asp:Label>
                            <asp:ImageButton ID="ibGAN5" runat="server" AlternateText="Sort" Visible="false"
                                CommandArgument="ibGAN5" CausesValidation="False" CommandName="FirstName"></asp:ImageButton>
                        </td>
                        <td width="5%" valign="top">
                            <asp:CheckBox ID="CHK1" runat="server" />
                        </td>
                    </tr>
                </table>
            </HeaderTemplate>
            <ItemTemplate>
                <table cellspacing="2" cellpadding="1" border="0" width="100%">
                    <tr>
                        <td valign="top" width="15%" align="left">
                            <%--<asp:LinkButton ID="lbgan1" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.fullname")%>'
                                CommandName='select'>
                            </asp:LinkButton>--%>
                            <asp:Label ID="lblfullname" runat="server" CssClass="normalTextSmaller " Text='<%#DataBinder.Eval(Container,"DataItem.fullname")%>'></asp:Label>
                        </td>
                        <td valign="top" width="15%" align="left">
                            <%-- <asp:LinkButton ID="LinkButton5" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.loginusername")%>'
                                CommandName='select'>
                            </asp:LinkButton>--%>
                            <asp:Label ID="lblloginusername" runat="server" CssClass="normalTextSmaller " Text='<%#DataBinder.Eval(Container,"DataItem.checkinempname")%>'></asp:Label>
                        <asp:Label ID="LblCheckid" Visible ="false" runat ="server" Text='<%#DataBinder.Eval(Container,"DataItem.Checkoutdatetime")%>'></asp:Label>
                        </td>
                        <td valign="top" width="15%" align="left">
                            <%--<asp:LinkButton ID="LinkButton4" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.employeetype")%>'
                                CommandName='select'>
                            </asp:LinkButton>--%>
                            <asp:Label ID="lblfullname1" runat="server" CssClass="normalTextSmaller " Text='<%#DataBinder.Eval(Container,"DataItem.employeetype")%>'></asp:Label>
                        </td>
                        <td valign="top" width="15%" align="left">
                            <%--<asp:LinkButton ID="LinkButton4" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.employeetype")%>'
                                CommandName='select'>
                            </asp:LinkButton>--%>
                            <asp:Label ID="Label1" runat="server" CssClass="normalTextSmaller " Text='<%#DataBinder.Eval(Container,"DataItem.branchname")%>'></asp:Label>
                        </td>
                        <td valign="top" width="17%" align="left">
                            <%--<asp:LinkButton ID="LinkButtonltime" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.logindatetime")%>'
                                CommandName='select'>
                            </asp:LinkButton>--%>
                            <asp:Label ID="lbllogindatetime" runat="server" Visible="false" CssClass="normalTextSmaller "
                                Text='<%# DataBinder.Eval(Container,"DataItem.checkindatetime")%>'></asp:Label>
                            <asp:Label ID="lbllogindatetimedisplay" runat="server" CssClass="normalTextSmaller "
                                Text='<%# getdate1(DataBinder.Eval(Container,"DataItem.checkindatetime"))%>'></asp:Label>
                        </td>
                        <td valign="top" width="17%" align="left">
                            
                              <asp:TextBox runat="server" ID="currtime" Width="30%" Text='<%#gettime()%>'></asp:TextBox>
                              <asp:TextBox runat="server" ID="currdate" Width="60%" Text='<%#getdate()%>'></asp:TextBox>
                          
                            <%-- <asp:LinkButton ID="LinkButton6" CssClass="normalTextSmaller" runat="server" Text='<%=FormatDateTime(Today, DateFormat.LongDate)%>'
                                CommandName='select'>
                            </asp:LinkButton>--%>
                        </td>
                        <td valign="top" width="5%" align="left">
                            <asp:CheckBox ID="Chklogin" runat="server" />
                        </td>
                    </tr>
                </table>
            </ItemTemplate>
        </asp:DataList>
        </td>
    </tr>
    </table>
    <%-- <table cellspacing="0" cellpadding="0" border="0" width="100%">
        <tr>
            <td width="10%" colspan="5">
                &nbsp;
            </td>
            <td width="60%">
                <asp:Label ID="lblpagecount" runat="server" CssClass="normalTextSmaller"></asp:Label>
            </td>
            <td width="40%" align="right">
                <asp:HyperLink ID="lbprev" runat="server" CssClass="normalTextSmaller" Text='&lt'></asp:HyperLink>
                <asp:HyperLink ID="lbnext" runat="server" CssClass="normalTextSmaller" Text='&gt'></asp:HyperLink>
            </td>
        </tr>
    </table>--%>
    <table cellspacing="0" cellpadding="0" border="0" width="100%">
        <tr>
            <td width="10%" colspan="5">
                &nbsp;
            </td>
            <td width="60%" align="left">
                <asp:Label ID="lblpagecount" runat="server" CssClass="normalTextSmaller"></asp:Label>
                <%--<BA:PagePosition ID="PagePosition" Visible="True" runat="server" />--%>
            </td>
            <td width="40%" align="right">
                <%-- <asp:HyperLink ID="lbprev" runat="server" CssClass="normalTextSmaller" Text='&lt'></asp:HyperLink>
                <asp:HyperLink ID="lbnext" runat="server" CssClass="normalTextSmaller" Text='&gt'></asp:HyperLink>--%>
                <asp:DropDownList ID="ddlpages" runat="server" AutoPostBack="True">
                </asp:DropDownList>
            </td>
        </tr>
    </table>
    <table>
        <tr>
            <td width="25%">
                &nbsp;
            </td>
            <td valign="top" align="left" width="8%">
                <input id="BtnLoginUser" accesskey="s" type="submit" value="Check Out" name="lbsubmit"
                    runat="server">
            </td>
            <td valign="top" align="left" width="15%">
                <input id="BtnLoginExitUser" runat="server" accesskey="e" name="lbSave" onclick="return BtnLoginExitUser_onclick()"
                    type="submit" value="Check Out &amp; Exit">
            <td valign="top" align="left" width="10%">
                <input id="btnclose" runat="server"  Visible="false" accesskey="c" type="button" value="Cancel">
            </td>
            <td width="42%">
            </td>
        </tr>
    </table>
    <%--<table height="447" cellspacing="0" cellpadding="0" width="100%" border="0">
        <tbody>
            
           
            <tr>
                <td width="354" colspan="2">
                    <img height="5" alt="" hspace="0" src="images/0x0.gif" width="1" border="0">
                </td>
            </tr>
            <tr>
                <td valign="top" align="center" colspan="2">
                    <table cellspacing="0" cellpadding="1" width="390" bgcolor="#eeeeee" border="0">
                        <tbody>
                            <tr>
                                <td align="center" bgcolor="#8caee1">
                                    <table height="1" cellspacing="0" cellpadding="1" width="100%" align="center" border="0">
                                        <tr>
                                            <td style="height: 17px">
                                                <font face="arial" size="2"><b>Log Out System</b></font>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center" bgcolor="#ffffff">
                                                <table cellspacing="0" cellpadding="0" width="356" align="center" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td class="logo" align="center" width="354" colspan="2">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="logo" align="center" width="354" colspan="2">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center" width="354" colspan="2">
                                                                &nbsp;
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="logo" align="center" width="354" colspan="2">
                                                                Log Out System
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center" width="354" colspan="2">
                                                                &nbsp;
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="liHead" align="center" width="354" colspan="2">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="litxt" valign="top" nowrap align="right" width="163" style="height: 21px">
                                                                <b>Log Out User Name:</b>
                                                            </td>
                                                            <td width="189" style="height: 21px">
                                                                <input class="fr2" id="txtUserid" type="text" maxlength="30" runat="server" name="txtUserid">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="354" colspan="2">
                                                                <img height="5" alt="" hspace="0" src="images/0x0.gif" width="1" border="0">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="litxt" valign="top" align="right" width="163">
                                                                <b>Password:</b>
                                                            </td>
                                                            <td width="189">
                                                                <input class="fr2" id="txtPassword" type="password" runat="server" name="txtPassword">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="354" colspan="2">
                                                                <img height="5" alt="" hspace="0" src="images/0x0.gif" width="1" border="0">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="354" colspan="2">
                                                                <img height="5" alt="" hspace="0" src="images/0x0.gif" width="1" border="0">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="163">
                                                                &nbsp;
                                                            </td>
                                                            <td width="189">
                                                                <input type="submit" id="lblogin" value="Log Out" runat="server">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center" width="354" colspan="2">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center" width="354" colspan="2">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center" width="100%" colspan="2">
                                                                <asp:Panel ID="pnlerr" runat="server">
                                                                    <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                        <tr>
                                                                            <td valign="top" align="left">
                                                                                <font face="tahoma" color="#ff3300" size="2">
                                                                                    <asp:Label ID="lblerrmessage" runat="server"></asp:Label></font>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </asp:Panel>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="center" width="100%" colspan="2">
                </td>
            </tr>
        </tbody>
    </table>--%>
     <table width="90%">
     <tr>
        <td align="left"  width="95%">        
        <asp:Label ID ="LblLogin" Text="Check In User" Visible="false" Font-Bold="true"  Font-Size="Smaller" CssClass="normalTextSmaller" runat="server"></asp:Label>        
        <asp:Label ID ="LblLogOut" Visible="false" Text="Following users are all ready Check Out" Font-Bold="true"  Font-Size="Smaller"   CssClass="normalTextSmaller" runat="server"></asp:Label>        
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
