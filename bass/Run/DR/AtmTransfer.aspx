<%@ Page Language="VB" AutoEventWireup="false"  CodeFile="AtmTransfer.aspx.vb" Inherits="BASS.Run_DR_AtmTransfer" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>ATM Transfer</title>
    <link href="../../css/styles.css" type="text/css" rel="stylesheet">

    <script language="javascript">
     function SelectAll(chkVal, idVal,conName) 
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
	   	   	
	   	   	
	   	   	
	 function CheckATM(checkname,errmsg)
	{   var run = document.getElementById("ddlrunno");
	    if (CountCB(checkname) == 0){
			alert(errmsg);
			return false;
		}
		else if (run.value == "")
		{
		    alert("Please select atleast one Run no");
		    return false;
		}
		else
		{
		    if (confirm("Do you want to tranfer ATM?")==true)
			return true;
		    else 
			return false;
		}
	}
	
	function CountCB(checkboxname)
	{
		var frm = document.forms[0];
		var vCount = 0;
		for (i=0; i<frm.length; i++){
		    if (frm.elements[i].name.indexOf(checkboxname) != -1) {
		       		if(frm.elements[i].checked == true) {
							vCount++;
						}
				} 
			}
		return vCount;
}

function ValidFunc(id) {
    __doPostBack(id, '');
}

function CheckLockStatus(objDDLrunno,objisMHlock,objisSNGlock,objManual) 
{
    var drid = objDDLrunno.options[objDDLrunno.selectedIndex].value;
    var lock = drid.split(',');
    var ismhlockT = lock[1];
    var issnglockT = lock[2];
    var manualT = lock[3];
    var ismhlockS = objisMHlock.value;
    var issnglockS = objisSNGlock.value;
    var manualS = objManual.value;
    var val;
//    alert(ismhlockS + '-' + issnglockS + '-' + manualS)
//    alert(ismhlockT + '-' + issnglockT + '-' + manualT)
    if ((ismhlockS == 1 && issnglockS == 1 && manualS == 1 && ismhlockT == 0 && issnglockT == 1 && manualT == 1) || (ismhlockS == 1 && ismhlockT == 0 )) {
        alert('You cannot transfer to this route because route atm officer do not have MH lock access.');
        objDDLrunno.options[0].selected = true;
        return false;
    } else if ((ismhlockS == 1 && issnglockS == 1 && manualS == 1 && ismhlockT == 1 && issnglockT == 0 && manualT == 1) || (issnglockS == 1 && issnglockT == 0)) {
        alert('You cannot transfer to this route because route atm officer do not have SNG lock access.');
        objDDLrunno.options[0].selected = true;
        return false;
    } else if ((ismhlockS == 1 && issnglockS == 1 && manualS == 1 && ismhlockT == 1 && issnglockT == 1 && manualT == 0) || (manualS == 1 && manualT == 0)) {
        alert('You cannot transfer to this route because route atm officer do not have FIXED lock access.');
        objDDLrunno.options[0].selected = true;
        return false;
    } else if ((ismhlockS == 1 && issnglockS == 1 && manualS == 1 && ismhlockT == 0 && issnglockT == 0 && manualS == 1) || (ismhlockS == 1 && issnglockS == 1 && ismhlockT == 0 && issnglockT == 0)) {
        alert('You cannot transfer to this route because route atm officer do not have MH & SNG lock access.');
        objDDLrunno.options[0].selected = true;
        return false;
    } else if ((ismhlockS == 1 && issnglockS == 1 && manualS == 1 && ismhlockT == 1 && issnglockT == 0 && manualS == 0) || (issnglockS == 1 && manualS == 1 && issnglockT == 0 && manualT == 0)) {
        alert('You cannot transfer to this route because route atm officer do not have FIXED & SNG lock access.');
        objDDLrunno.options[0].selected = true;
        return false;
    } else if ((ismhlockS == 1 && issnglockS == 1 && manualS == 1 && ismhlockT == 0 && issnglockT == 1 && manualS == 0) || (ismhlockS == 1 && manualS == 1 && ismhlockT == 0 && manualT == 0)) {
        alert('You cannot transfer to this route because route atm officer do not have FIXED & MH lock access.');
        objDDLrunno.options[0].selected = true;
        return false;
    } else if (ismhlockS == 1 && issnglockS == 1 && manualS == 1 && ismhlockT == 0 && issnglockT == 0 && manualS == 0) {
        alert('You cannot transfer to this route because route atm officer do not have FIXED,MH & SNG lock access.');
        objDDLrunno.options[0].selected = true;
        return false;
    //} else { __doPostBack(id, ''); }
    } else { __doPostBack(objDDLrunno, ''); }

}
	
    </script>

</head>
<body bottommargin="0" topmargin="0" leftmargin="0" rightmargin="0">
    <form id="form1" runat="server">
        <table cellspacing="0" cellpadding="0" width="100%" border="0">
            <tr>
                <td valign="middle">
                    <asp:Panel ID="pnl" runat="server">
                        <table cellspacing="0" cellpadding="0" width="100%" border="0">
                            <tr>
                                <td class="tableHeaderText" valign="top" align="left" bgcolor="#117fc0" colspan="6">
                                    <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td valign="top" width="100%" colspan="6">
                                    <table cellpadding="0" cellspacing="0" border="0" width="100%">
                                        <tr>
                                            <td valign="top" align="left">
                                                <span class="normalTextSmallerBold">Run No :</span></td>
                                            <td valign="top" align="left">
                                                <asp:Label ID="lblrno" runat="server" CssClass="normalTextSmaller"></asp:Label></td>
                                            <td valign="top" align="left">
                                                <span class="normalTextSmallerBold">Branch :</span></td>
                                            <td valign="top" align="left">
                                                <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmaller"></asp:Label></td>
                                            <td valign="top" align="left">
                                                <span class="normalTextSmallerBold">Run Date :</span></td>
                                            <td valign="top" align="left">
                                                <asp:Label ID="lblrdate" runat="server" CssClass="normalTextSmaller"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left">
                                                <span class="normalTextSmallerBold">AtmOfficer1 :</span></td>
                                            <td valign="top" align="left">
                                                <asp:Label ID="lbloff1" runat="server" CssClass="normalTextSmaller"></asp:Label></td>
                                            <td valign="top" align="left">
                                                <span class="normalTextSmallerBold">AtmOfficer2 :</span></td>
                                            <td valign="top" align="left">
                                                <asp:Label ID="lbloff2" runat="server" CssClass="normalTextSmaller"></asp:Label></td>
                                            <td valign="top" align="left">
                                                <span class="normalTextSmallerBold">
                                                    <asp:Label ID="Label1" runat="server" CssClass="normalTextSmallerBold"></asp:Label></span></td>
                                            <td valign="top" align="left">
                                                <span class="normalTextSmallerBold">
                                                    <asp:Label ID="Label2" runat="server" CssClass="normalTextSmallerBold"></asp:Label></span></td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td height="1" colspan="3" valign="top" bgcolor="black">
                                    <img src="../../Images/0x0.GIF" border="0" height="1"></td>
                            </tr>
                            <tr>
                                <td class="tableHeaderText" valign="top" align="left" bgcolor="#117fc0" colspan="3">
                                    <asp:Label ID="Label4" Text="Please Select atleast one ATM/Stop" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td valign="top" width="25%">
                                    <span class="normalTextSmallerBold">ATM / STOPS :</span></td>
                                <td valign="top">
                                    <asp:CheckBoxList ID="Chklcustomer" runat="server" CssClass="normalTextSmaller" DataTextField="atmnumber"
                                        DataValueField="dailyrunatmid" RepeatColumns="5">
                                    </asp:CheckBoxList>
                                </td>
                                <td valign="top" align="center">
                                    <asp:CheckBox ID="Chkallbranch" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                                        onclick="javascript:SelectAll(this.checked,this.id,'Chklcustomer');"></asp:CheckBox></td>
                            </tr>
                            <tr>
                                <td class="tableHeaderText" valign="top" align="left" bgcolor="#117fc0" colspan="3">
                                    <asp:Label ID="Label3" Text="Transfer to" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td valign="top" align="left" width="25%">
                                    <span class="normalTextSmallerBold">Run No :<font color="red"> <b></b></font></span>
                                </td>
                                <td valign="top">
                                    <asp:DropDownList ID="ddlrunno" runat="server" CssClass="fr2" EnableViewState="true" DataTextField="runno"
                                        DataValueField="dailyrunidlock" CausesValidation="false"  onchange="return ValidFunc(this);" AutoPostBack="true">
                                    </asp:DropDownList>
                                    <asp:HiddenField ID="hdnismhlock" runat="server" />
                                    <asp:HiddenField ID="hdnissnglock" runat="server" />
                                    <asp:HiddenField ID="hdnmanual" runat="server" />
                                </td>
                                <td valign="top" align="right">
                                    <div id="idiv" runat="server" style="overflow: auto; position: relative; height: 70px;
                                        border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                        width: 250px; border-bottom: black 1px solid; background-color: LightBlue;">
                                        <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                            <tr>
                                                <td>
                                                    <span class="normalTextSmallerBold">Run No :</span></td>
                                                <td>
                                                    <asp:Label ID="lbldivrun" runat="server" CssClass="normalTextSmallerBold"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <span class="normalTextSmallerBold">Branch :</span></td>
                                                <td>
                                                    <asp:Label ID="lbldivbranch" runat="server" CssClass="normalTextSmallerBold"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <span class="normalTextSmallerBold">Run Date :</span></td>
                                                <td>
                                                    <asp:Label ID="lbldivrundate" runat="server" CssClass="normalTextSmallerBold"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <span class="normalTextSmallerBold">AtmOfficer1 :</span></td>
                                                <td>
                                                    <asp:Label ID="lbldivatm1" runat="server" CssClass="normalTextSmallerBold"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <span class="normalTextSmallerBold">AtmOfficer2 :</span></td>
                                                <td>
                                                    <asp:Label ID="lbldivatm2" runat="server" CssClass="normalTextSmallerBold"></asp:Label></td>
                                            </tr>
                                        </table>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td width="25%">
                                </td>
                                <td class="normalTextSmaller">
                                    <asp:Label ID="lblmessage" runat="server" ForeColor="red" EnableViewState="false"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="25%">
                                </td>
                                <td>
                                    <input id="lbsubmit" runat="server" type="submit" value="Submit" />
                                    <input id="lbclose" runat="server" type="button" onclick="window.close();" value="Exit" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Label ID="lblrtclose" runat="server" Font-Bold="true" ForeColor="red" Visible="false"></asp:Label>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
