<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editatmlock" CodeFile="editatmlock.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Machine/Stop &nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Edit Atm Lock </font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
    <script language="javascript" type="text/jscript">
<!--

        function getLowerNumber() {
            if (document.all.ctl00$CPH2$upperlock[0].checked == true || document.all.ctl00$CPH2$upperlock[1].checked == true) {

                if (document.all.ctl00$CPH2$txtupperlocksrno.value == "") {
                    alert("Please enter upper lock number");
                    document.all.ctl00$CPH2$txtupperlocksrno.focus();
                    return false;
                }
            }
			
			if (document.all.ctl00$CPH2$upperlock[2].checked == true) {
				debugger
                if (document.all.ctl00$CPH2$txtupperlocksrno.value.length != 6) {
                    alert("Please enter upper lock number of 6 Digit For Perto");
                    document.all.ctl00$CPH2$txtupperlocksrno.focus();
                    return false;
                }
            }

            if (document.all.ctl00$CPH2$cbislower.checked == true) {
                //alert("cbislower");
                if (document.all.ctl00$CPH2$lowerlock[0].checked != true && document.all.ctl00$CPH2$lowerlock[1].checked != true && document.all.ctl00$CPH2$lowerlock[2].checked != true) {
                    alert("Please select one of the options");
                    return false;
                }
                if (document.all.ctl00$CPH2$lowerlock[0].checked == true || document.all.ctl00$CPH2$lowerlock[1].checked == true) {
                    //alert("txt");
                    if (document.all.ctl00$CPH2$txtlowerlocksrno.value == "") {
                        alert("Please enter lower lock number");
                        document.all.ctl00$CPH2$txtlowerlocksrno.focus();
                        return false;
                    }
                }

            }
            //alert("prev");
            //dvlrf.disabled=false;
            //alert("next");
            //dvlrf.disabled=false;
            if (Page_ClientValidate() == true) {
                return true;
            }
            else {
                return false;
            }
        }

        function getLowerLock() {
            if (document.all.ctl00$CPH2$cbislower.checked == true) {
                d1.disabled = false;
                dvlrf.disabled = false;
                /*if (document.all.ctl00$CPH2$lowerlock[0].checked!=true || document.all.ctl00$CPH2$lowerlock[1].checked!=true || document.all.ctl00$CPH2$lowerlock[2]!=true)
                {
                alert("Please select one of the options");
                return false;
                }*/
            }
            else {
                d1.disabled = true;
                dvlrf.disabled = true;

                document.all.ctl00$CPH2$lowerlock[0].checked = false;
                document.all.ctl00$CPH2$lowerlock[1].checked = false;
                document.all.ctl00$CPH2$lowerlock[2].checked = false;
                document.all.ctl00$CPH2$lrf[0].checked = false;
                document.all.ctl00$CPH2$lrf[1].checked = false;
                document.all.ctl00$CPH2$lrf1[0].checked = false;
                document.all.ctl00$CPH2$lrf1[1].checked = false;
                document.all.ctl00$CPH2$txtlowerlocksrno.value = "";
            }
        }

        function getLock() {
            var r1 = document.all.ctl00$CPH2$upperlock.length
            //alert(r1)	
            //alert(document.all.ctl00$CPH2$upperlock[i].value);
            if (document.all.ctl00$CPH2$upperlock[0].checked == true) {
                getCheck();
                document.all.ctl00$CPH2$lowerlock[0].disabled = true;
                document.all.ctl00$CPH2$lowerlock[0].checked = false;
                document.all.ctl00$CPH2$lowerlock[1].disabled = false;
                document.all.ctl00$CPH2$lowerlock[2].disabled = false;
                document.all.ctl00$CPH2$txtupperlocksrno.disabled = false;

                document.all.ctl00_CPH2_Radlockgenration1.disabled = false;
                document.all.ctl00_CPH2_Radlockgenration2.disabled = false;

                
            
              

            }
            if (document.all.ctl00$CPH2$upperlock[1].checked == true) {
                getCheck();
                document.all.ctl00$CPH2$lowerlock[0].disabled = false;
                document.all.ctl00$CPH2$lowerlock[1].disabled = true;
                document.all.ctl00$CPH2$lowerlock[1].checked = false;
                document.all.ctl00$CPH2$lowerlock[2].disabled = false;
                document.all.ctl00$CPH2$rf[0].checked = false;
                document.all.ctl00$CPH2$rf[1].checked = false;
                document.all.ctl00$CPH2$fr[0].checked = false;
                document.all.ctl00$CPH2$fr[1].checked = false;
                document.all.ctl00$CPH2$rf[0].disabled = true;
                document.all.ctl00$CPH2$rf[1].disabled = true;
                document.all.ctl00$CPH2$fr[0].disabled = true;
                document.all.ctl00$CPH2$fr[1].disabled = true;
                document.all.ctl00$CPH2$txtupperlocksrno.value = "";
                document.all.ctl00$CPH2$txtupperlocksrno.disabled = false;


                document.all.ctl00_CPH2_Radlockgenration1.checked = false;
                document.all.ctl00_CPH2_Radlockgenration2.checked = false;

                document.all.ctl00_CPH2_Radlockgenration1.disabled = true;
                document.all.ctl00_CPH2_Radlockgenration2.disabled = true;

 

            }

            if (document.all.ctl00$CPH2$upperlock[4].checked == true) {
                document.all.ctl00$CPH2$lowerlock[0].disabled = false;
                document.all.ctl00$CPH2$lowerlock[1].disabled = false;
                document.all.ctl00$CPH2$lowerlock[2].disabled = true;
                document.all.ctl00$CPH2$lowerlock[2].checked = false;
                document.all.ctl00$CPH2$rf[0].checked = false;
                document.all.ctl00$CPH2$rf[1].checked = false;
                document.all.ctl00$CPH2$fr[0].checked = false;
                document.all.ctl00$CPH2$fr[1].checked = false;
                document.all.ctl00$CPH2$rf[0].disabled = true;
                document.all.ctl00$CPH2$rf[1].disabled = true;
                document.all.ctl00$CPH2$fr[0].disabled = true;
                document.all.ctl00$CPH2$fr[1].disabled = true;
                document.all.ctl00$CPH2$txtupperlocksrno.value = "";
                document.all.ctl00$CPH2$txtupperlocksrno.disabled = true;

                document.all.ctl00_CPH2_Radlockgenration1.checked = false;
                document.all.ctl00_CPH2_Radlockgenration2.checked = false;

                document.all.ctl00_CPH2_Radlockgenration1.disabled = true;
                document.all.ctl00_CPH2_Radlockgenration2.disabled = true;

              
                
            }

	     if (document.all.ctl00$CPH2$upperlock[2].checked == true) {
            document.all.ctl00$CPH2$lowerlock[0].checked = false;
            document.all.ctl00$CPH2$lowerlock[1].checked = false;
            document.all.ctl00$CPH2$lowerlock[2].checked = false;

            document.all.ctl00$CPH2$lrf[0].checked = false;
            document.all.ctl00$CPH2$lrf[1].checked = false;
            document.all.ctl00$CPH2$lrf1[0].checked = false;
            document.all.ctl00$CPH2$lrf1[1].checked = false;
            document.all.ctl00$CPH2$cbislower.checked == false;
            document.all.ctl00$CPH2$rf.checked == false;
           
            document.all.ctl00$CPH2$lrf[0].disabled = true;
            document.all.ctl00$CPH2$lrf[1].disabled = true;
            document.all.ctl00$CPH2$lrf1[0].disabled = true;
            document.all.ctl00$CPH2$lrf1[1].disabled = true;

            document.all.ctl00$CPH2$lowerlock[0].disabled = true;
            document.all.ctl00$CPH2$lowerlock[1].disabled = true;
            document.all.ctl00$CPH2$lowerlock[2].disabled = true;

            document.all.ctl00_CPH2_Radlockgenration1.checked = false;
            document.all.ctl00_CPH2_Radlockgenration2.checked = false;
            document.all.ctl00_CPH2_Radlockgenration1.disabled = true;
            document.all.ctl00_CPH2_Radlockgenration2.disabled = true;
            document.all.ctl00$CPH2$cbislower.disabled = true;
            document.all.ctl00_CPH2_rbroutef.disabled = true;
            document.all.ctl00_CPH2_rbrouter.disabled = true;
            d1.disabled = true;
            dvlrf.disabled = true;
            dvlrfl.disabled = true;
            }


             if (document.all.ctl00$CPH2$upperlock[3].checked == true) {
            document.all.ctl00$CPH2$lowerlock[0].checked = false;
            document.all.ctl00$CPH2$lowerlock[1].checked = false;
            document.all.ctl00$CPH2$lowerlock[2].checked = false;

            document.all.ctl00$CPH2$lrf[0].checked = false;
            document.all.ctl00$CPH2$lrf[1].checked = false;
            document.all.ctl00$CPH2$lrf1[0].checked = false;
            document.all.ctl00$CPH2$lrf1[1].checked = false;
            document.all.ctl00$CPH2$cbislower.checked == false;
            document.all.ctl00$CPH2$rf.checked == false;
           
            document.all.ctl00$CPH2$lrf[0].disabled = true;
            document.all.ctl00$CPH2$lrf[1].disabled = true;
            document.all.ctl00$CPH2$lrf1[0].disabled = true;
            document.all.ctl00$CPH2$lrf1[1].disabled = true;

            document.all.ctl00$CPH2$lowerlock[0].disabled = true;
            document.all.ctl00$CPH2$lowerlock[1].disabled = true;
            document.all.ctl00$CPH2$lowerlock[2].disabled = true;

            document.all.ctl00_CPH2_Radlockgenration1.checked = false;
            document.all.ctl00_CPH2_Radlockgenration2.checked = false;
            document.all.ctl00_CPH2_Radlockgenration1.disabled = true;
            document.all.ctl00_CPH2_Radlockgenration2.disabled = true;
            document.all.ctl00$CPH2$cbislower.disabled = true;
            document.all.ctl00_CPH2_rbroutef.disabled = true;
            document.all.ctl00_CPH2_rbrouter.disabled = true;
            d1.disabled = true;
            dvlrf.disabled = true;
            dvlrfl.disabled = true;
        }

    }
        function testlock() {
            if (document.all.ctl00_CPH2_rbusnglock.checked == true || document.all.ctl00_CPH2_rbufixed.checked == true) {
                document.all.ctl00_CPH2_rbroutef.disabled = true;
                document.all.ctl00_CPH2_rbrouter.disabled = true;
            }
            else {
                document.all.ctl00$CPH2$rbroutef.disabled = false;
                document.all.ctl00$CPH2$rbrouter.disabled = false;
            }
            if (document.all.ctl00$CPH2$upperlock[0].checked == true) {
                document.all.ctl00$CPH2$lowerlock[0].disabled = true;
            }

            if (document.all.ctl00$CPH2$cbislower.checked == true) {
                if (document.all.ctl00$CPH2$lowerlock[0].disabled == true) {
                    dvlrf.disabled = false;
                }

                if (document.all.ctl00$CPH2$lowerlock[1].checked == true) {
                    dvlrf.disabled = true;
                }
            }

            if (document.all.ctl00$CPH2$cbislower.checked == false) {
                d1.disabled = true;
                dvlrf.disabled = true;
                dvlrfl.disabled = true;
            }


        }
        function getCheck() {
            document.all.ctl00$CPH2$rf[0].disabled = false;
            document.all.ctl00$CPH2$rf[1].disabled = false;


            if (document.all.ctl00$CPH2$rf[0].checked == true) {
                document.all.ctl00$CPH2$fr[1].checked = true;
            }
            if (document.all.ctl00$CPH2$rf[1].checked == true) {
                document.all.ctl00$CPH2$fr[0].checked = true;
            }
        }

        function getLCheck() {
            document.all.ctl00$CPH2$lrf[0].disabled = false;
            document.all.ctl00$CPH2$lrf[1].disabled = false;

            if (document.all.ctl00$CPH2$lrf[0].checked == true) {
                document.all.ctl00$CPH2$lrf1[1].checked = true;
            }
            if (document.all.ctl00$CPH2$lrf[1].checked == true) {
                document.all.ctl00$CPH2$lrf1[0].checked = true;
            }
        }

        function getLower() {
            var r1 = document.all.ctl00$CPH2$lowerlock.length
            //alert(document.all.ctl00$CPH2$upperlock[i].value);
            if (document.all.ctl00$CPH2$lowerlock[0].checked == true) {
                getLCheck();
                //document.all.ctl00$CPH2$lowerlock[0].disabled=true;
                //document.all.ctl00$CPH2$lowerlock[1].disabled=false;
                //document.all.ctl00$CPH2$lowerlock[2].disabled=false;
                document.all.ctl00$CPH2$txtlowerlocksrno.disabled = false;

                document.all.ctl00_CPH2_Radlockgenration1.disabled = false;
                document.all.ctl00_CPH2_Radlockgenration2.disabled = false;


            }

            if (document.all.ctl00$CPH2$lowerlock[1].checked == true) {
                getLCheck();
                document.all.ctl00$CPH2$lrf[0].checked = false;
                document.all.ctl00$CPH2$lrf[1].checked = false;
                document.all.ctl00$CPH2$lrf1[0].checked = false;
                document.all.ctl00$CPH2$lrf1[1].checked = false;
                document.all.ctl00$CPH2$lrf[0].disabled = true;
                document.all.ctl00$CPH2$lrf[1].disabled = true;
                document.all.ctl00$CPH2$lrf1[0].disabled = true;
                document.all.ctl00$CPH2$lrf1[1].disabled = true;
                document.all.ctl00$CPH2$txtlowerlocksrno.disabled = false;

                document.all.ctl00_CPH2_Radlockgenration1.checked = false;
                document.all.ctl00_CPH2_Radlockgenration2.checked = false;

                document.all.ctl00_CPH2_Radlockgenration1.disabled = true;
                document.all.ctl00_CPH2_Radlockgenration2.disabled = true;


            }

            if (document.all.ctl00$CPH2$lowerlock[2].checked == true) {

                //document.all.ctl00$CPH2$lowerlock[0].disabled=false;
                //document.all.ctl00$CPH2$lowerlock[1].disabled=false;
                //document.all.ctl00$CPH2$lowerlock[2].disabled=true;				

                document.all.ctl00$CPH2$lrf[0].checked = false;
                document.all.ctl00$CPH2$lrf[1].checked = false;
                document.all.ctl00$CPH2$lrf1[0].checked = false;
                document.all.ctl00$CPH2$lrf1[1].checked = false;
                document.all.ctl00$CPH2$lrf[0].disabled = true;
                document.all.ctl00$CPH2$lrf[1].disabled = true;
                document.all.ctl00$CPH2$lrf1[0].disabled = true;
                document.all.ctl00$CPH2$lrf1[1].disabled = true;
                document.all.ctl00$CPH2$txtlowerlocksrno.disabled = true;

                document.all.ctl00_CPH2_Radlockgenration1.checked = false;
                document.all.ctl00_CPH2_Radlockgenration2.checked = false;

                document.all.ctl00_CPH2_Radlockgenration1.disabled = true;
                document.all.ctl00_CPH2_Radlockgenration2.disabled = true;

            }
        }
//-->
    </script>
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tbody>
            <tr>
                <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                    <asp:Label ID="lbltitle" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Atm Id <font color="red"><b></b></font></span>
                </td>
                <td valign="top">
                    <asp:Label ID="lblatmid" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                    <asp:Label ID="lblflg" runat="server" Visible="False" CssClass="normalTextSmallerBold"></asp:Label>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Upper Lock <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    &nbsp;<asp:RadioButton ID="rbumhlock" runat="server" CssClass="normalTextSmallerBold"
                        Text="MH" GroupName="upperlock"   ></asp:RadioButton>&nbsp;<asp:RadioButton ID="rbusnglock"
                            runat="server" CssClass="normalTextSmallerBold" Text="SNG" GroupName="upperlock"></asp:RadioButton>
    &nbsp;<asp:RadioButton ID="rbuperto" runat="server" CssClass="normalTextSmallerBold"
                        Text="Perto" GroupName="upperlock"></asp:RadioButton>
                    &nbsp;<asp:RadioButton ID="rbuSecuram" runat="server" CssClass="normalTextSmallerBold"
                        Text="Securam" GroupName="upperlock"></asp:RadioButton>
       &nbsp;<asp:RadioButton ID="rbufixed" runat="server" CssClass="normalTextSmallerBold"
                            Text="Fixed" GroupName="upperlock"></asp:RadioButton>
                 
                </td>
            </tr>
            
            <asp:Panel ID="panel1" runat="server" Visible="True">
                <tr>
                    <td valign="top" align="left" width="25%">
                    </td>
                    <td valign="top">
                        <span class="normalTextSmallerBold">Route</span> &nbsp;
                        <asp:RadioButton ID="rbroutef" runat="server" CssClass="normalTextSmallerBold" GroupName="rf"
                            Text="F"></asp:RadioButton>&nbsp;
                        <asp:RadioButton ID="rbrouter" runat="server" CssClass="normalTextSmallerBold" GroupName="rf"
                            Text="R"></asp:RadioButton>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%">
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <span class="normalTextSmallerBold">FLM</span>&nbsp;&nbsp;&nbsp;
                        <asp:RadioButton ID="rbflmf" runat="server" CssClass="normalTextSmallerBold" GroupName="fr"
                            Text="F" Enabled="False"></asp:RadioButton>&nbsp;
                        <asp:RadioButton ID="rbflmr" runat="server" CssClass="normalTextSmallerBold" GroupName="fr"
                            Text="R" Enabled="False"></asp:RadioButton>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%" class="normalTextSmallerBold">
                        Lock Serial No
                    </td>
                    <td valign="top">
                        <asp:TextBox ID="txtupperlocksrno" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvulock" runat="server" CssClass="normalTextSmaller"
                            Enabled="False" Display="Dynamic" ErrorMessage="Please enter upper lock no" ControlToValidate="txtupperlocksrno"
                            EnableClientScript="True"></asp:RequiredFieldValidator>
                    </td>
                </tr>
            </asp:Panel>

                 <asp:Panel ID="panelLG"  runat="server"  Visible="true"  >
              <tr>
           
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Lock Genration<font color="red"><b></b></font></span>
                    

                </td>
                <td valign="top" bgcolor="#eeeeee">
                  
                    <div id="Div1">
                        <asp:RadioButton ID="Radlockgenration1" runat="server" CssClass="normalTextSmallerBold" Text="1" 
                            GroupName="lowerlock2"></asp:RadioButton>&nbsp;<asp:RadioButton ID="Radlockgenration2" runat="server"
                                CssClass="normalTextSmallerBold" Text="2" GroupName="lowerlock2"></asp:RadioButton>
                       
                    </div>
                </td>
            </tr>
            </asp:Panel>

            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Lower Lock <font color="red"><b></b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:CheckBox ID="cbislower" runat="server"></asp:CheckBox>&nbsp;
                    <div id="d1">
                        <asp:RadioButton ID="rblmhlock" runat="server" CssClass="normalTextSmallerBold" Text="MH"
                            GroupName="lowerlock"></asp:RadioButton>&nbsp;<asp:RadioButton ID="rblsnglock" runat="server"
                                CssClass="normalTextSmallerBold" Text="SNG" GroupName="lowerlock"></asp:RadioButton>
                        &nbsp;<asp:RadioButton ID="rblfixed" runat="server" CssClass="normalTextSmallerBold"
                            Text="Fixed" GroupName="lowerlock"></asp:RadioButton>
                    </div>
                </td>
            </tr>

           

            <tr>
                <td style="height: 7px" valign="top" align="left" width="25%">
                </td>
                <td style="height: 7px" valign="top">
                    <span class="normalTextSmallerBold">Route</span>&nbsp;
                    <div id="dvlrf">
                        <asp:RadioButton ID="rblroutef" runat="server" CssClass="normalTextSmallerBold" Text="F"
                            GroupName="lrf"></asp:RadioButton>&nbsp;
                        <asp:RadioButton ID="rblrouter" runat="server" CssClass="normalTextSmallerBold" Text="R"
                            GroupName="lrf"></asp:RadioButton></div>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <span class="normalTextSmallerBold">FLM</span>&nbsp; &nbsp;&nbsp;
                    <div id="dvlrfl">
                        <asp:RadioButton ID="rblflmf" runat="server" CssClass="normalTextSmallerBold" Text="F"
                            GroupName="lrf1" Enabled="False"></asp:RadioButton>&nbsp;
                        <asp:RadioButton ID="rblflmr" runat="server" CssClass="normalTextSmallerBold" Text="R"
                            GroupName="lrf1" Enabled="False"></asp:RadioButton></div>
                </td>
            </tr>

        

            <tr>
                <td valign="top" align="left" width="25%" class="normalTextSmallerBold">
                    Lock Serial No
                </td>
                <td valign="top">
                    <asp:TextBox ID="txtlowerlocksrno" runat="server" CssClass="fr2" MaxLength="50" Enabled="False"></asp:TextBox><asp:RequiredFieldValidator
                        ID="rfvllock" runat="server" CssClass="normalTextSmaller" ControlToValidate="txtlowerlocksrno"
                        ErrorMessage="Please Enter Lower Lock no" Display="Dynamic" EnableClientScript="True"
                        Enabled="False"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Remarks</span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtremarks" runat="server" CssClass="fr2" MaxLength="500" Rows="4"
                        Width="320" TextMode="MultiLine"></asp:TextBox><input id="atmlowerlockid" type="hidden"
                            runat="server">
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top">
                    <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblmodifiedon" runat="server">Modified On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                        EnableClientScript="True" DisplayMode="BulletList" HeaderText="We have found following Errors"
                        ShowSummary="True"></asp:ValidationSummary>
                </td>
            </tr>
            <tr id="treroutine" runat="server" visible="false">
                <td width="100%" colspan="2">
                    <table cellspacing="2" cellpadding="3" width="100%" border="0">
                        <tr>
                            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                                <asp:Label ID="lblroute" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left">
                                <asp:GridView ID="grdRoutine" runat="server" AutoGenerateColumns="false" Width="100%"
                                    HeaderStyle-BackColor="#eeeeee" CssClass="GridHeader">
                                    <Columns>
                                        <asp:BoundField DataField="branchname" HeaderText="Branch Name">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="servicetype" HeaderText="Service Type">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="rundate" HeaderText="Run Date" DataFormatString="{0:d}">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="runno" HeaderText="Run No">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="routeid" HeaderText="Route Id">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                </td>
            </tr>
            <tr id="trflm" runat="server" visible="false">
                <td width="100%" colspan="2">
                    <table cellspacing="2" cellpadding="3" width="100%" border="0">
                        <tr>
                            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                                <asp:Label ID="lblFlm" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left">
                                <asp:GridView ID="grdFLM" runat="server" AutoGenerateColumns="false" Width="100%"
                                    HeaderStyle-BackColor="#eeeeee" CssClass="GridHeader">
                                    <Columns>
                                        <asp:BoundField DataField="notifytime" HeaderText="Notify Time" DataFormatString="{0:d}">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="complaintno" HeaderText="Complaint No">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="statusname" HeaderText="Status" >
                                        <itemstyle horizontalalign="Center" />
                                        </asp:BoundField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td width="100%" colspan="2">
                    <table cellspacing="2" cellpadding="3" width="100%" border="0">
                        <tr>
                            <td width="24%">
                                &nbsp;
                            </td>
                            <td valign="top" align="left">
                                <input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server" >&nbsp;
                                <input
                                    id="lbSave" accesskey="E" type="submit" value="Submit &amp; Exit" name="lbSave"
                                    runat="server">&nbsp;<input id="lbapprove" accesskey="A" type="submit" value="Submit &amp; Approve"
                                        name="lbapprove" runat="server">&nbsp;<input id="btnclose" accesskey="C" type="button"
                                            value="Cancel" runat="server">
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="normalTextSmaller" align="center" colspan="2">
                    <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
                </td>
            </tr>
            <tr>
                <td valign="top" colspan="2">
                    <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span>
                </td>
            </tr>
            <tr>
                <td valign="top" colspan="2" height="215">
                    <span class="normalTextSmaller"><font color="red"><b>*</b></font>Submit : <b>ALT+S ;</b></span>&nbsp;<span
                        class="normalTextsmaller">Submit And Exit : <b>ALT+E ;</b></span>&nbsp;<span class="normalTextsmaller">Submit
                            &amp; Approve : <b>ALT+A ;</b></span>&nbsp;<span class="normalTextSmaller">Cancel :
                                <b>ALT+C</b></span>
                </td>
            </tr>
    </table>
</asp:Content>
