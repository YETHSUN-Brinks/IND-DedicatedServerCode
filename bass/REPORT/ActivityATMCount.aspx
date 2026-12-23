<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ActivityATMCount.aspx.vb" Inherits="ActivityATMCount"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        title="Home" href="../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;MIS&nbsp;</font>
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Route
        Reconcilliation Report</font>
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
    </script>

    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
    </table>
    <table cellspacing="1" cellpadding="1" width="100%" border="0">
   
       <tr>
                        <td valign="top" width="20%" align="left" style="height: 110px">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="Label7" runat="server" Text="Region"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                        </td>
                        <td valign="top" style="height: 110px" bgcolor="#eeeeee">
                            <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td width="85%">
                                        <div runat="server" id="d1" style="overflow: auto; position: absolute; height: 100px;
                                            border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                            width: 555px; border-bottom: black 1px solid; background-color: transparent;">
                                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkRegion" AutoPostBack="True"
                                                RepeatDirection="Horizontal" DataValueField="zoneid" DataTextField="zonename"
                                                RepeatColumns="3">
                                            </asp:CheckBoxList>
                                        </div>
                                    </td>
                                    <td align="right" valign="top">
                                        <asp:CheckBox runat="server" AutoPostBack="true" CssClass="normalTextSmallerbold" ID="chlallregion" onClick="javascript:SelectAll(this.checked,this.id,'chkRegion');"
                                            Text="Select All" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
       <tr>
                        <td valign="top" width="20%" align="left" style="height: 110px">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="Label1" runat="server" Text="Branch"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                        </td>
                        <td valign="top" style="height: 110px">
                            <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td width="85%">
                                        <div runat="server" id="Div1" style="overflow: auto; position: absolute; height: 100px;
                                            border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                            width: 555px; border-bottom: black 1px solid; background-color: transparent;">
                                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" 
                                                ID="chkbranch" IsPostBack="True"
                                                RepeatDirection="Horizontal" DataValueField="branchid" DataTextField="branchname"
                                                RepeatColumns="3" AutoPostBack="True">
                                            </asp:CheckBoxList>
                                        </div>
                                    </td>
                                    <td align="right" valign="top">
                                        <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" AutoPostBack="true" ID="chkallBranch" onClick="javascript:SelectAll(this.checked,this.id,'chkbranch');"
                                            Text="Select All" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" width="20%" align="left" style="height: 110px">
                            <span class="normalTextSmallerBold">Activity<font color="red"> <b></b></font></span>
                        </td>

                           <td valign="top" style="height: 110px" bgcolor="#eeeeee">
                            <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                <tr>
                                   <td width="85%">
                                        <div runat="server" id="Div5" style="overflow: auto; position: absolute; height: 100px;
                                            border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                            width: 555px; border-bottom: black 1px solid; background-color: transparent;">
                                        <asp:CheckBoxList ID="Chklactivity" runat="server" RepeatColumns="3" CssClass="normaltextsmaller"
                                            DataTextField="activitycode" DataValueField="activityid">
                                        </asp:CheckBoxList>
                                     </div>
                                   </td>
                                   <td align="right" valign="top">
                                    <asp:CheckBox ID="Chkallactivity" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                                        onclick="javascript:SelectAll(this.checked,this.id,'Chklactivity');"></asp:CheckBox>
                                   </td>
                                 </tr>
                           </table>
                           </td>
                   </tr>
                 <tr>
                        <td valign="top" width="20%" align="left" style="height: 110px">
                            <span class="normalTextSmallerBold">Service Group<font color="red"> <b></b></font></span>
                        </td>

                           <td valign="top" style="height: 110px" >
                            <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                <tr>
                                   <td width="85%">
                                        <div runat="server" id="Div4" style="overflow: auto; position: absolute; height: 100px;
                                            border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                            width: 555px; border-bottom: black 1px solid; background-color: transparent;">
                                        <asp:CheckBoxList ID="chklservicegroup" runat="server" RepeatColumns="3" CssClass="normaltextsmaller"
                                            DataTextField="servicegroup" DataValueField="servicegroupid">
                                        </asp:CheckBoxList>
                                     </div>
                                   </td>
                                   <td align="right" valign="top">
                                    <asp:CheckBox ID="Chkallsvr" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                                        onclick="javascript:SelectAll(this.checked,this.id,'chklservicegroup');"></asp:CheckBox>
                                   </td>
                                 </tr>
                           </table>
                           </td>
                   </tr>
                    
       <%--<tr>
                        <td valign="top" width="20%" align="left" style="height: 110px">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="Label2" runat="server" Text="Billing customer"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                        </td>
                        <td valign="top" style="height: 110px" bgcolor="#eeeeee">
                            <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td width="85%">
                                        <div runat="server" id="Div2" style="overflow: auto; position: absolute; height: 100px;
                                            border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                            width: 555px; border-bottom: black 1px solid; background-color: transparent;">
                                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkBilltoCust" AutoPostBack="True"
                                                RepeatDirection="Horizontal" DataValueField="billtocustomerid" DataTextField="billtocustomer"
                                                RepeatColumns="3">
                                            </asp:CheckBoxList>
                                        </div>
                                    </td>
                                    <td align="right" valign="top">
                                        <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="chkAllBilltocust" AutoPostBack="true"
                                            onClick="javascript:SelectAll(this.checked,this.id,'chkBilltoCust');" Text="Select All" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
       <tr>
                        <td valign="top" width="20%" align="left" style="height: 110px">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="Label3" runat="server" Text="Service Customer"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                        </td>
                        <td valign="top" style="height: 110px">
                            <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td width="85%">
                                        <div runat="server" id="Div3" style="overflow: auto; position: absolute; height: 100px;
                                            border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                            width: 555px; border-bottom: black 1px solid; background-color: transparent;">
                                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkServiceCust" 
                                                RepeatDirection="Horizontal" DataValueField="billtocustomerid" DataTextField="billtocustomer"
                                                RepeatColumns="3">
                                            </asp:CheckBoxList>
                                        </div>
                                    </td>
                                    <td align="right" valign="top">
                                        <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="chkALLCustomer" AutoPostBack="true"
                                            onClick="javascript:SelectAll(this.checked,this.id,'chkServiceCust');" Text="Select All" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>--%>

                    <tr>
                        <td valign="top" align="left" style="width: 176px">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="lbltodt" runat="server" Text="Year"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                        </td>
                        <%--<td valign="top" class="normalTextSmallerbold">
                            <asp:TextBox runat="server" ID="txttodt" MaxLength="10" CssClass="fr4"> </asp:TextBox>
                            [DD/MM/YYYY]&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txttodt" ErrorMessage="Please Inseart To Date "
                                ID="Requiredfieldvalidator2" Display="None"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" Display="None"
                                ErrorMessage="Please enter proper From Date Ex. 01/02/2007" ControlToValidate="txttodt"
                                ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                        </td>--%>
                         <td valign="top" class="normalTextSmallerbold"  colspan="2" bgcolor="#eeeeee">
                         <div style="margin-top:3px">
                         <asp:DropDownList ID="ddlyear" runat="server"  />
                         </div>
                        </td>
                    </tr>
       <tr>
                        <td valign="top" align="left" style="width: 176px">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="lblfrmdt" runat="server" Text="Month"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                        </td>
                       <%-- <td valign="top" class="normalTextSmallerbold" colspan="2" bgcolor="#eeeeee">
                            <asp:TextBox runat="server" ID="txtfromdt" MaxLength="10" CssClass="fr4"> </asp:TextBox>
                            [DD/MM/YYYY]&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtfromdt" ErrorMessage="Please Inseart From Date "
                                ID="Requiredfieldvalidator6" Display="None"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" Display="None"
                                ErrorMessage="Please enter proper From Date Ex. 01/02/2007" ControlToValidate="txtfromdt"
                                ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                        </td>--%>
                        <td valign="top" class="normalTextSmallerbold" colspan="2" >
                          <asp:DropDownList ID="ddlmonth" runat="server" />
                        </td>
                    </tr>
                  <tr>
                        <td valign="top" align="left" style="width: 176px">
                            <span class="normalTextSmallerbold">
                            <asp:Label ID="Label4" runat="server" Text="Report Type"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                        </td>
                        <td valign="top" class="normalTextSmallerbold" colspan="2" bgcolor="#eeeeee">
                           <asp:RadioButton runat="server" ID="rdbtnSummaryrpt" Checked="true" CssClass="fr4" GroupName='reporttype' Text='Summary Report' />
                            <asp:RadioButton runat="server" ID="rdbtnDeatilATMrpt"  CssClass="fr4" GroupName='reporttype' Text='Detail Report' />                     
                        </td>
                    </tr>
       
                     <%--<tr>
                        <td valign="top" align="left" style="width: 176px">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="Label4" runat="server" Text="Report Type"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                        </td>
                        <td valign="top" class="normalTextSmallerbold" colspan="2" bgcolor="#eeeeee">
                           <asp:RadioButton runat="server" ID="rdbtnSummaryrpt"  CssClass="fr4" GroupName='reporttype' Text='Summary Report' />
                            <asp:RadioButton runat="server" ID="rdbtnActiveATMrpt"  CssClass="fr4" GroupName='reporttype' Text='Active ATM Report' />
                             <asp:RadioButton runat="server" ID="rdbtnHandoverATMrpt"  CssClass="fr4" GroupName='reporttype' Text='Hand Over ATM Report' />
                              <asp:RadioButton runat="server" ID="rdbtnTakeoverATMrpt"  CssClass="fr4" GroupName='reporttype' Text='Take Over ATM Report' />
                        </td>
                    </tr>--%>
    </table>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td>
                <p>
                    &nbsp;</p>
            </td>
        </tr>
        <tr>
            <td width="100%">
                <table cellspacing="2" cellpadding="2" width="100%" border="0">
                    <tr align="left">
                       <%-- <td width="20%">
                        </td>
                        <td width="10%"  bgcolor="#eeeeee">
                            <input id="lbsubmit" accesskey="s" type="submit" autopostback="true"  value="Submit" name="lbsubmit" runat="server">
                        </td>
                        <td width="73%" align="left"  bgcolor="#eeeeee">
                            <input id="btnclose" accesskey="c" type="button" onclick="cancelme('../Default.aspx');"
                                value="Cancel" runat="server" name="btnclose">
                        </td>--%>
                         <td width="24%">
                            &nbsp;</td>
                        <td valign="top" align="left">
                          <%--  <input id="lbsubmit" accesskey="S" type="submit" value="Submit" autopostback="True" runat="server"
                                style="width: 92px; height: 24px" />--%>
                                
                              <%--  <asp:Button runat="server" CausesValidation="false" ID="lbsubmit" Text="Submit" OnClick="lbsubmit_Click" />--%>
                              <asp:Button runat="server" ID="btnsubmit" Text="Submit" />
                               
                                <input id="btnclose" accesskey="c" type="button" onclick="cancelme('../Default.aspx');"
                                value="Cancel" runat="server" name="btnclose" /></td>
                        <td valign="top" align="left">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <table>
        <tr>
            <td>
                &nbsp;</td>
            <td class="normalTextSmaller" style="width: 567px">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td style="width: 567px" valign="top" colspan="3">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span>&nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td align="center" width="100%" colspan="4">
                <!--#Include virtual="../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
