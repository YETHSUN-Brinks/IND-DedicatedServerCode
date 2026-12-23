<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.FuelStopReport" CodeFile="FuelStopReport.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        title="Home" href="../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;MIS&nbsp;</font>
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Stops
        Attended Report</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <script language="javascript">
        function cancelme(pageurl) {
            window.location.href = pageurl;
        }

        function validate() {
            if (CountCB("ckroutno") == 0) {
                alert("Please select atleast one route no")
                return false;
            }
            else {
                return true;
            }

        }
        function ValidateModuleList(source, args) {
            var chkListModules = document.getElementById('<%= ckbranch.ClientID %>');
            var chkListinputs = chkListModules.getElementsByTagName("input");
            for (var i = 0; i < chkListinputs.length; i++) {
                if (chkListinputs[i].checked) {
                    args.IsValid = true;
                    return;
                }
            }
            args.IsValid = false;
        }		
    </script>

    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <table cellspacing="1" cellpadding="1" width="100%" border="0">
        
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Branch<font color="red"><b>*</b></font></span>
            </td>
            <td valign="middle" width="65%" bgcolor="#eeeeee">
                <div runat="server" id="Div1" style="border: 1px solid black; overflow: auto; position: static; height: 140px;
                    width: 777px; background-color: transparent;">
                    <asp:CheckBoxList ID="ckbranch" runat="server" CssClass="normalTextSmaller" RepeatDirection="Horizontal"
                        RepeatColumns="5" DataValueField="branchid" CausesValidation="false"  DataTextField="branchname">
                    </asp:CheckBoxList>
                </div>
               <%-- <asp:CustomValidator runat="server" ID="cvchkBranch"
  ClientValidationFunction="ValidateModuleList"
  ErrorMessage="Please Select Atleast one branch" ></asp:CustomValidator>--%>
              
            </td>
            <td valign="top" width="13%">
                <asp:CheckBox ID="chkallbranch"  runat="server" Text="Select All"
                    CssClass="normalTextSmallerBold" onclick="javascript:SelectAll(this.checked,this.id,'ckbranch');">
                </asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Service Group</span>
            </td>
            <td valign="middle" width="65%">
               <asp:Label ID="lblSvcGrp" Text="BAIPL" runat=server> </asp:Label>
            </td>
            
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Service Sub Group</span>
            </td>
            <td valign="middle" width="65%" bgcolor="#eeeeee">
                <div runat="server" id="Div2" style="border: 1px solid black; overflow: auto; position: static; height: 140px;
                    width: 779px; background-color: transparent;">
                       <asp:CheckBoxList ID="ChkServiceSubGrp" runat="server" CssClass="normalTextSmaller"
                        RepeatDirection="Horizontal" RepeatColumns="4"  AutoPostBack="true"  DataValueField="servicesubgroupid" DataTextField="servicesubgroup">
                    </asp:CheckBoxList>
                </div>
            </td>
            <td valign="top" width="13%">
                <asp:CheckBox ID="ChkAllServiceSubGrp" AutoPostBack="true"  runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'ChkServiceSubGrp');"></asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%" style="height: 35px">
                <span class="normalTextSmallerBold">Service Type</span>
            </td>
            <td valign="middle" width="65%" style="height: 35px">
                <div runat="server" id="Div3" style="border: 1px solid black; overflow: auto; position: static; height: 140px;
                    width: 778px; background-color: transparent;">
                    <asp:CheckBoxList ID="chkServiceType" runat="server" CssClass="normalTextSmaller"
                        RepeatDirection="Horizontal" RepeatColumns="4" DataValueField="servicetypeid" DataTextField="servicetype">
                    </asp:CheckBoxList>
                </div>
            </td>
            <td valign="top" width="13%" style="height: 35px">
                <asp:CheckBox ID="ChkAllServiceType" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'chkServiceType');"></asp:CheckBox>
            </td>
        </tr>
        
       <tr>
                        <td valign="top" align="left" style="width: 176px; height: 14px;">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="lblfrmdt" runat="server" Text="From Date"></asp:Label><font color="red"><b>*</b>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                        </td>
                       <td valign="top" class="normalTextSmallerbold" style="height: 14px" bgcolor="#eeeeee">
                            <asp:TextBox runat="server" ID="txtfromdt" MaxLength="10" CssClass="fr4"> </asp:TextBox>
                            [DD/MM/YYYY]&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                         <asp:RequiredFieldValidator runat="server" ControlToValidate="txtfromdt" ErrorMessage="Please Insert To Date "
                                ID="Requiredfieldvalidator1"  ValidationGroup="test"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ValidationGroup="test"
                                ErrorMessage="Please enter proper From Date Ex. 01/02/2013" ControlToValidate="txtfromdt" 
                                ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                        </td>
       </tr>
      <tr>
                       <td valign="top" align="left" style="width: 176px">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="lbltodt" runat="server" Text="To Date"></asp:Label><font color="red"><b>*</b>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                        </td>
                        <td valign="top" class="normalTextSmallerbold">
                            <asp:TextBox runat="server" ID="txttodt" MaxLength="10" CssClass="fr4"> </asp:TextBox>
                            [DD/MM/YYYY]&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                         <asp:RequiredFieldValidator runat="server" ControlToValidate="txttodt" ErrorMessage="Please Insert To Date "
                                ID="Requiredfieldvalidator2"  ValidationGroup="test"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ValidationGroup="test"
                                ErrorMessage="Please enter proper From Date Ex. 01/02/2013" ControlToValidate="txttodt" 
                                ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                        </td>
      </tr>
      <tr>
                       <td valign="top" align="left" style="width: 176px">
                               <span class="normalTextSmallerbold">
                                  <asp:Label ID="lblAtmNo" runat="server" Text="Stop Description"></asp:Label>
                                </span>
                                <%--<font color="red"><b>*</b>&nbsp;&nbsp;&nbsp;&nbsp;--%>
                        </td>

                        <td valign="top" class="normalTextSmallerbold" bgcolor="#eeeeee">
                            <asp:TextBox runat="server" ID="txtStop" MaxLength="5" CssClass="fr4" 
                                Width="213px"></asp:TextBox>
                            
                        </td>

      </tr>
     
        <tr>
                        <td valign="top" align="left" style="width: 176px; height: 14px;">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="Label1" runat="server" Text="Report Type"></asp:Label><font color="red"><b>*</b>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                        </td>
                       <td valign="top" class="normalTextSmallerbold" style="height: 14px" >
                             <asp:RadioButton ID="rdbbyStop" runat="server" Text="By Stop"  GroupName="Report Type"></asp:RadioButton>
                                 <asp:RadioButton ID="rdbByServiceType" runat="server" Text="By Service Tpye" GroupName="Report Type"></asp:RadioButton>
                                  </td>
       </tr>
     
        
    </table>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td colspan="3">
            </td>
        </tr>
        <tr>
            <td colspan="3">
                <p>
                    &nbsp;</p>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="4">
                <table cellspacing="2" cellpadding="2" width="100%" border="0">
                    <tr align="left">
                        <td width="20%">
                        </td>
                        <td width="10%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
                        </td>
                        <td width="73%" align="left">
                            <input id="btnclose" accesskey="c" type="button" onclick="cancelme('../Default.aspx');"
                                value="Cancel" runat="server" name="btnclose">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <table>
        <tr>
            <td>
                &nbsp;
            </td>
            <td class="normalTextSmaller" style="width: 567px">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
            <td style="width: 567px" valign="top" colspan="3">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
            <td align="center" width="100%" colspan="4">
                <!--#Include virtual="../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
