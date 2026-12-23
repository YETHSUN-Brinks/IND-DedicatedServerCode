<%@ Page Title="" Language="VB" AutoEventWireup="false"
    CodeFile="frmVaultEntry.aspx.vb" Inherits="BASS.frmVaultEntry" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <title></title>
    <link id="LINK1" href="~/Css/Styles.css" type="text/css" runat="server" rel="stylesheet" />
    <script src="../jquery/jquery-1.8.0.min.js" type="text/javascript"></script>
    <script src="../jquery/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
    <script src="../jquery/jquery.ui.timepicker.js" type="text/javascript"></script>
     <LINK id="LINK2" href="Css/Styles.css" type="text/css"  runat=server rel="stylesheet">


    <style type="text/css">

        .bold-row td,
        .bold-row input[type="text"] {
            font-weight: bold;
        }

        body {
            font-size: 8px;
        }

        .smlheading input[type="text"] {
            font-size: 10px;
        }

        .Topheading {
            font-size: 12px;
            margin-right: 5px;
        }

            .Topheading td {
                font-size: 12px;
                margin-right: 5px;
            }

        .form-element input[type="text"] {
            font-size: 12px;
        }

         .form-element td{
            margin-left: 12px;
         }

         .line {
            height: 15px;
            background-color: rgb(134 196 255 / 67%);
            border-top: 1px solid #0066cc; 
            border-bottom: 1px solid #0066cc;
         }

    </style>






</head>

<script src="../jquery/jquery-1.8.0.min.js" type="text/javascript"></script>
<script src="../jquery/jquery-1.6.min.js" type="text/javascript"></script>
<script src="../jquery/jquery-1.7.1.min.js" type="text/javascript"></script>
<script src="../jquery/jquery-1.7.2.min.js" type="text/javascript"></script>
<script src="../Jquery/jquery-1.4.2.min.js" type="text/javascript"></script>
<link type="text/css" href="../Css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" />
<script type="text/javascript" src="../jquery/jquery-1.7.2.min.js"></script>
<script type="text/javascript" src="../jquery/jquery-ui-1.8.19.custom.min.js"></script>
<script type="text/javascript" src="../jquery/jquery.ui.timepicker.js"></script>





<script type="text/javascript">

    window.onload = function () {
        var inputFields = document.querySelectorAll("input[type='text']");

        inputFields.forEach(function (inputField) {
            inputField.addEventListener('paste', handlePaste);
            inputField.onkeypress = restrictInput;

        });


    }

    function handlePaste(event) {
        var pastedText = event.clipboardData.getData('text/plain');
        var inputField = event.target;

        if (!/^\d+$/.test(pastedText)) {
            event.preventDefault();
            return;
        }

        var amount = parseInt(pastedText);
        if (amount < 0) {
            inputField.style.color = 'red';
        } else {
            inputField.style.color = '';
        }
    }


    function restrictInput(event) {
        var keyCode = event.keyCode ? event.keyCode : event.which;
        var allowedKeys = [47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57];

        if (allowedKeys.indexOf(keyCode) === -1) {
            event.preventDefault();
        }
    }



    function validateDateFormat() {
        var dateValue = document.getElementById('<%= txtVaultdate.ClientID %>').value;
        var dateFormatRegex = /^\d{2}\/\d{2}\/\d{4}$/;

        if (!dateFormatRegex.test(dateValue)) {
            alert("Please enter date in the format dd/MM/yyyy.");
            return false;
        }
        return true;
    }

    function redirectToCDP() {
        window.location.href = "/cdp/Default.aspx"; 
    }

    function redirectTomainlist() {
        window.location.href = "/cdp/vaultbalance/FrmVaultBalanceMainListing.aspx";
    }


</script>



<body style="background: #a2c1c1">
    <form id="form1" runat="server">

          <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
      <tr>
          <td width="100%" colspan="2" align="left" valign="middle" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif"
              height="58">
              <table cellspacing="0" cellpadding="0" border="0" width="100%">
                  <tr>
                      <td width="10%" valign="top">
                          <asp:Image runat="server" ID="imglogo"  ImageUrl="~/Images/logo.gif"/>
                      </td>
                      <td width="100%">
                          <table cellspacing="0" cellpadding="0" border="0" width="100%">
                              <tr>
                                  <td width="100%" valign="bottom">
                                      <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                          <tr>
                                              <td width="70%">
                                                  &nbsp;</td>
                                              <td>
                                                  <a href="#" runat="server" id="athelp" title="Help">Help</a></td>
                                              <td>
                                                  <a href="#" title="Contact" runat="server" id="atcontact">Contact</a></td>
                                              <td>
                                                  <a href="~/logout.aspx" title="Sign out" runat="server" id="atso">Sign Out</a></td>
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

 <tr style="font-weight:600;">
    <td class="line" colspan="2" bgcolor="#0066cc" height="1">
       <div style="padding-left: 7px;">
           <span style="cursor:pointer;" onclick="redirectToCDP()" >Home  >> </span>
           <span style="cursor:pointer" onclick="redirectTomainlist()" >Vault Main Listing >></span>
           <span >New Entry</span>
       </div>
    </td>
</tr>



       <tr>    <td height="10%">&nbsp; </td></tr>

</table>

        <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">

            <tr>
                <td valign="top">
                    <table cellspacing="2" cellpadding="0" border="0" width="100%">
                        <tr class="Topheading">
                            <td class="smlheading" valign="top" width="32%" style="margin-right:10px;">Billing Customer  </td>

                            <td width="2%">&nbsp;</td>
                            <td class="smlheading" valign="top" width="18%">Branch </td>
                           
                            <td width="2%">&nbsp;</td>
                            <td class="smlheading" valign="top" width="10%">Vault Date</td>
                            
                            <td width="2%">&nbsp;</td>
                            <td width="20%">&nbsp; </td>
                           
                        </tr>

                        <tr class="form-element">

                            <td valign="top" width="32%">
                                <asp:DropDownList ID="ddlbilltocust" runat="server" Width="100%" DataTextField="billtocustomer" DataValueField="billtocustomerid" Enabled="false" Style="font-weight: bold;">
                                    <asp:ListItem Text="NKGSB" Value="71" Selected="True"></asp:ListItem>
                                </asp:DropDownList>
                            </td>

                             <td width="2%">&nbsp;</td>
 

                            <td valign="top" width="18%">
                                <asp:DropDownList ID="ddlbranch" runat="server" Width="100%" DataTextField="branchname" DataValueField="branchid" Enabled="true" Style="font-weight: bold;">
									<asp:ListItem Text="--Select--" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="MUMBAI BYCULLA" Value="6" ></asp:ListItem>
									<asp:ListItem Text="PUNE" Value="32" ></asp:ListItem>
                                </asp:DropDownList>
                            </td>

                            <td width="2%">&nbsp;</td>
 

                            <td valign="top" width="10%">
                                <asp:TextBox ID="txtVaultdate" runat="server" ClientIDMode="Static"></asp:TextBox>
                            </td>

                            <td width="2%">&nbsp;</td>
 



                            <td width="40%" align="center">
                                <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../images/search1.gif" AlternateText="Search"
                                    AccessKey="s" OnClientClick="return validateDateFormat();" />
                                <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>
                            </td>

                        </tr>
                    </table>
                </td>
            </tr>
            <tr>    <td height="10%">&nbsp; </td></tr>
          

            <tr>
                <td height="1" valign="top" bgcolor="#ffffff">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1" /></td>
            </tr>
            <tr>
                <td height="1" bgcolor="#000000" valign="top">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1" /></td>
            </tr>

            <tr>
                <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
                        <tr>
                            <td width="100%">
                                <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
                                    <tr>
                                        <td class="smlheading" valign="top" width="7.5%"></td>
                                        <td class="smlheading" valign="top" width="42%" style="background-color: burlywood; font-weight:bold;">Note</td>
                                        <td class="smlheading" valign="top" width="18%" style="background-color: coral; font-weight:bold;">Coin</td>
                                        <td class="smlheading" valign="top" width="5%" style="background-color: darkgoldenrod;"></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" border="1" width="100%">
                                    <tr>
                                        <td>
                                            <table cellspacing="0" cellpadding="0" border="1" width="100%" style="font-weight: bold;">
                                                <tr>
                                                    <td class="smlheading"      valign="top" width="6%"></td>
                                                    <td class="smlheading"      valign="top" width="2.5%"></td>
                                                    <td class="smlheading note" valign="top" width="5.5%" style="background-color: burlywood;">500</td>
                                                    <td class="smlheading note" valign="top" width="5.5%" style="background-color: burlywood;">200</td>
                                                    <td class="smlheading note" valign="top" width="5.5%" style="background-color: burlywood;">100</td>
                                                    <td class="smlheading note" valign="top" width="5.5%" style="background-color: burlywood;">50</td>
                                                    <td class="smlheading note" valign="top" width="5.5%" style="background-color: burlywood;">20</td>
                                                    <td class="smlheading note" valign="top" width="5.5%" style="background-color: burlywood;">10</td>
                                                    <td class="smlheading note" valign="top" width="4.5%" style="background-color: burlywood;">5</td>
                                                    <td class="smlheading note" valign="top" width="4.5%" style="background-color: burlywood;">2</td>
                                                    <td class="smlheading note" valign="top" width="4.5%" style="background-color: burlywood;">1</td>
                                                    <td class="smlheading coin" valign="top" width="4%"   style="background-color: coral;">20</td>
                                                    <td class="smlheading coin" valign="top" width="4%"   style="background-color: coral;">10</td>
                                                    <td class="smlheading coin" valign="top" width="4%"   style="background-color: coral;">5</td>
                                                    <td class="smlheading coin" valign="top" width="4%"   style="background-color: coral;">2</td>
                                                    <td class="smlheading coin" valign="top" width="4%"   style="background-color: coral;">1</td>
                                                    <td class="smlheading"      valign="top" width="5.5%" style="background-color: darkgoldenrod;">Total</td>

                                                </tr>
                                            </table>
                                        </td>

                                    </tr>

                                    <tr>
                                        <td class="smlheading" valign="top" width="8%">
                                            <asp:TextBox ID="OldVaultID" Width="120" Enabled="false" runat="server" Style="display: none;">0</asp:TextBox>
                                        </td>
                                    </tr>


                                    <tr>
                                        <td class="smlheading" valign="top" width="100%">
                                            <table id="vaultBalanceTable" cellspacing="0" cellpadding="0" border="1" width="100%">
                                                <tr>
                                                    <td class="smlheading" valign="top" width="15%" style="font-weight:bold;">Opening Balance</td>

                                                    <td class="smlheading" valign="top" width="5%" style="text-align: center; font-weight:bold;">Pcs
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt500Note_OP" Width="75" Enabled="false" runat="server" Style="font-size: 10px;">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt200Note_OP" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt100Note_OP" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt50Note_OP" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt20Note_OP" Width="70" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt10Note_OP" Width="70" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt5Note_OP" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt2Note_OP" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt1Note_OP" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt20Coin_OP" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt10Coin_OP" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt5Coin_OP" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt2Coin_OP" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt1Coin_OP" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="5%">
                                                        <asp:TextBox ID="txtOpenBalanceTotal" Width="75" Enabled="false" runat="server" Style="font-weight: bold;">0</asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="smlheading" valign="top" width="15%"></td>
                                                    <td class="smlheading" valign="top" width="5%" style="text-align: center; font-weight:bold;">Amt
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read500Note_OP" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read200Note_OP" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read100Note_OP" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read50Note_OP" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read20Note_OP" Width="70" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read10Note_OP" Width="70" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read5Note_OP" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read2Note_OP" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read1Note_OP" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read20Coin_OP" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read10Coin_OP" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read5Coin_OP" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read2Coin_OP" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read1Coin_OP" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="5%">
                                                        <asp:TextBox ID="readOpenBalanceTotal" Width="75" Enabled="false" runat="server" Style="font-weight: bold;">0</asp:TextBox>
                                                    </td>

                                                </tr>

                                                <tr>
                                                    <td class="smlheading" valign="top" width="15%" style="font-weight:bold;">Pickup</td>

                                                    <td class="smlheading" valign="top" width="5%" style="text-align: center; font-weight:bold;">Pcs
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt500Note_IN" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt200Note_IN" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt100Note_IN" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt50Note_IN" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt20Note_IN" Width="70" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt10Note_IN" Width="70" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt5Note_IN" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt2Note_IN" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt1Note_IN" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt20Coin_IN" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt10Coin_IN" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt5Coin_IN" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt2Coin_IN" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt1Coin_IN" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="5%">
                                                        <asp:TextBox ID="txtVaultInTotal" Width="75" Enabled="false" runat="server" Style="font-weight: bold;">0</asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="smlheading" valign="top" width="15%" />
                                                    <td class="smlheading" valign="top" width="5%" style="text-align: center; font-weight:bold;">Amt
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read500Note_IN" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read200Note_IN" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read100Note_IN" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read50Note_IN" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read20Note_IN" Width="70" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read10Note_IN" Width="70" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read5Note_IN" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read2Note_IN" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read1Note_IN" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read20Coin_IN" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read10Coin_IN" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read5Coin_IN" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read2Coin_IN" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read1Coin_IN" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="5%">
                                                        <asp:TextBox ID="readVaultInTotal" Width="75" Enabled="false" runat="server" Style="font-weight: bold;">0</asp:TextBox>
                                                    </td>

                                                </tr>



                                                <tr>
                                                    <td class="smlheading" valign="top" width="15%"style="font-weight:bold;">Delivery Deposit</td>

                                                    <td class="smlheading" valign="top" width="5%" style="text-align: center;font-weight:bold;">Pcs
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt500Note_OUT" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt200Note_OUT" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt100Note_OUT" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt50Note_OUT" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt20Note_OUT" Width="70" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt10Note_OUT" Width="70" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt5Note_OUT" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt2Note_OUT" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt1Note_OUT" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt20Coin_OUT" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt10Coin_OUT" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt5Coin_OUT" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt2Coin_OUT" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt1Coin_OUT" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="5%">
                                                        <asp:TextBox ID="txtVaultOutTotal" Width="75" Enabled="false" runat="server" Style="font-weight: bold;">0</asp:TextBox>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td class="smlheading" valign="top" width="15%"></td>
                                                    <td class="smlheading" valign="top" width="5%" style="text-align: center;font-weight:bold;">Amt
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read500Note_OUT" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read200Note_OUT" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read100Note_OUT" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read50Note_OUT" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read20Note_OUT" Width="70" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read10Note_OUT" Width="70" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read5Note_OUT" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read2Note_OUT" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read1Note_OUT" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read20Coin_OUT" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read10Coin_OUT" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read5Coin_OUT" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read2Coin_OUT" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read1Coin_OUT" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="5%">
                                                        <asp:TextBox ID="readVaultOutTotal" Width="75" Enabled="false" runat="server" Style="font-weight: bold;">0</asp:TextBox>
                                                    </td>

                                                </tr>

                                                <tr class="bold-row">
                                                    <td class="smlheading" valign="top" width="15%">Closing Balance</td>

                                                    <td class="smlheading" valign="top" width="5%" style="text-align: center;">Pcs
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt500Note_Closing" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt200Note_Closing" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt100Note_Closing" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt50Note_Closing" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt20Note_Closing" Width="70" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt10Note_Closing" Width="70" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt5Note_Closing" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt2Note_Closing" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="txt1Note_Closing" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt20Coin_Closing" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt10Coin_Closing" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt5Coin_Closing" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt2Coin_Closing" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="txt1Coin_Closing" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="5%">
                                                        <asp:TextBox ID="txtVaultClosingTotal" Width="75" Enabled="false" runat="server" Style="font-weight: bold;">0</asp:TextBox>
                                                    </td>
                                                </tr>

                                                <tr class="bold-row">

                                                    <td class="smlheading" valign="top" width="15%"></td>
                                                    <td class="smlheading" valign="top" width="5%" style="text-align: center;">Amt </td>

                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read500Note_Closing" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read200Note_Closing" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read100Note_Closing" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read50Note_Closing" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read20Note_Closing" Width="70" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read10Note_Closing" Width="70" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read5Note_Closing" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read2Note_Closing" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="3%">
                                                        <asp:TextBox ID="read1Note_Closing" Width="60" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read20Coin_Closing" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read10Coin_Closing" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read5Coin_Closing" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read2Coin_Closing" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="2%">
                                                        <asp:TextBox ID="read1Coin_Closing" Width="50" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>
                                                    <td class="smlheading" valign="top" width="5%">
                                                        <asp:TextBox ID="readVaultClosingTotal" Width="75" Enabled="false" runat="server">0</asp:TextBox>
                                                    </td>

                                                </tr>

                                            </table>
                                        </td>
                                    </tr>

                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table width="100%" cellpadding="0" cellspacing="0" border="0" class="tan-border">
                                    <tr>
                                        <td>&nbsp
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table width="100%" cellpadding="0" cellspacing="0" border="0" class="tan-border">
                                    <tr>
                                        <td>&nbsp
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table width="100%" cellpadding="0" cellspacing="0" border="0" class="tan-border">
                                    <tr>
                                        <td>&nbsp
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table width="100%" cellpadding="0" cellspacing="0" border="0" class="tan-border">
                                    <tr>
                                        <td>
                                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td width="30%"></td>

                                                    <td width="5%"> <asp:Button runat="server" ID="btnsubmit" Text="Submit" OnClientClick="return confirm('Ensure your closing balance is correct, once you Click on “OK” button system will not allow to edit or modify entry?');" Style="cursor: pointer;" /></td> <td width="1%">&nbsp;</td>
 
                                                       
                                                    <td width="5%"> <asp:Button runat="server" ID="bntclose" Text="Close" OnClick="redirectToDefault"  Style="cursor: pointer;" /></td> <td width="1%">&nbsp;</td>
 
                                                       
                                                    <td width="5%"> <asp:Button runat="server" ID="btnviewmis" Text="View MIS" Style="cursor: pointer;" OnClick="btnviewmis_Click" /></td> <td width="1%">&nbsp;</td>
 
                                                       
                                                    <td width="40%" > </td>
                                                          
               

                                              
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
                <td valign="top" colspan="2" width="100%">
                    <BA:PagePosition ID="PagePosition" Visible="True" runat="server" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:ValidationSummary ID="vsmessage" CssClass="normalTextSmaller" runat="server"
                        DisplayMode="BulletList" EnableClientScript="True" HeaderText="We have found following Errors."
                        ShowSummary="True"></asp:ValidationSummary>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left">
                    <asp:Label ID="lblhotkey" runat="server"></asp:Label>
                </td>
            </tr>

             <tr>
     <td align="center">
         <asp:Label ID="lblcr" Font-Names="arial" Font-Size="8px" runat="server"></asp:Label>
     </td>
 </tr>
        </table>
    </form>
</body>
</html>

