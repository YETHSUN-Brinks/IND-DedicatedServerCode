<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.CDPAnalysisReport" CodeFile="CDPAnalysisReport.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>
<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
     &nbsp;&nbsp;<img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Master Run&nbsp;</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
<script language =javascript >
 
        function SelectAll(chkVal, idVal, conName) {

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

function CheckTodate()
{

var todate=document.getElementById('<%=txttodate.ClientID%>')


if(todate.value != ""){
if(getdateValidationGT('<%=txttodate.ClientID%>','To ')==false){
return false;
}
}
if (Page_ClientValidate() == true){				
			return true;
		}else{
			return false;
		} 
		return true;
}
</script>
    

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"> CDP Analysis Reports </asp:Label></td>
        </tr>
        <tr>
            <td  valign="top" align="left" style="width: 84px; height: 122px;">
                <span class="normalTextSmallerBold">Branch<font color="red"> <b>*</b></font></span></td>
           <td valign="top" style="height: 122px" align="left">
                            <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td style="width: 85%">
                                        <div runat="server" id="Div1" style="overflow: auto; position: absolute; height: 100px;
                                            border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                            width: 555px; border-bottom: black 1px solid; background-color: transparent;">
                                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" 
                                                ID="chkbranch" IsPostBack="True"
                                                RepeatDirection="Horizontal" DataValueField="branchid" DataTextField="branchname"
                                                RepeatColumns="3" AutoPostBack="false" >
                                            </asp:CheckBoxList>
                                           
                                        </div>
                                        
                                    </td>
                                    <td align="right" valign="top">
                                        <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" AutoPostBack="false" ID="chkallBranch" onClick="javascript:SelectAll(this.checked,this.id,'chkbranch');"
                                            Text="Select All" />
                                    </td>
                                </tr>
                            </table>
                        </td>
        </tr>
         <tr>
            <td  valign="top" align="left" style="width: 84px; height: 122px;">
                <span class="normalTextSmallerBold">Billing Customer<font color="red"> <b></b></font></span></td>
           <td valign="top" style="height: 122px" bgcolor="#eeeeee">
                            <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td style="width: 85%">
                                        <div runat="server" id="Div2" style="overflow: auto; position: absolute; height: 100px;
                                            border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                            width: 555px; border-bottom: black 1px solid; background-color: transparent;">
                                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" 
                                                ID="chkbillcust" IsPostBack="True"
                                                RepeatDirection="Horizontal" DataValueField="billtocustomerid" DataTextField="billtocustomer"
                                                RepeatColumns="3" AutoPostBack="false" >
                                            </asp:CheckBoxList>
                                        </div>
                                    </td>
                                    <td align="right" valign="top">
                                        <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" AutoPostBack="false" ID="chkallBilltocust" onClick="javascript:SelectAll(this.checked,this.id,'chkbillcust');"
                                            Text="Select All" />
                                    </td>
                                </tr>
                            </table>
                        </td>
        </tr>
        
          <tr>
            <td  valign="top" align="left" style="width: 84px" >
                <span class="normalTextSmallerBold">Pickup Date<font color="red"> <b>*</b></font></span></td>
            <td style="height: 19px" valign="top" width="85%">
               <asp:TextBox ID="txttodate"  runat="server" CssClass="fr2"></asp:TextBox>
                 <asp:RequiredFieldValidator
                    ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter To date" ControlToValidate="txttodate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005"
                        ControlToValidate="txttodate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                            </td>

        </tr>
         <tr>
           <td valign="top" align="left" style="height: 19px; width: 84px;">
                    <span class="normalTextSmallerBold">Report Type<font color="red"> <b></b></font>
                    </span>
                </td>
           <td style="height: 19px" valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                    <asp:RadioButton GroupName="Annexure" ID="rdroute" runat="server" Text="By Route " Checked="true" />
                    <br />
                    <asp:RadioButton GroupName="Annexure" ID="rdbilltocust" runat="server" Text="By Bill to Customer " />
                    
                    <br />
                    <asp:RadioButton GroupName="Annexure" ID="rdbmerging" runat="server" Text="Merging/Non Merging " />
                    <br />
                    </td>

        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                    EnableClientScript="True"></asp:ValidationSummary>
            </td>
        </tr>
       
         <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td style="width: 16%">
                            &nbsp;</td>
                        <td valign="top" align="left">
                            <input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server"
                                style="width: 92px; height: 24px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                                    id="btnclose" style="width: 92px; height: 24px" accesskey="C" type="button" value="Cancel"
                                    name="btnclose" onclick="cancelme('../default.aspx');"></td>
                        <td valign="top" align="left">
                        </td>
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
        </table>
</asp:Content>
