<%@ Page Language="C#" AutoEventWireup="true" CodeFile="StopClientCodeMobileOTP.aspx.cs" Inherits="management_cit_StopClientCodeMobileOTP_StopClientCodeMobileOTP" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Map Mobile</title>
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link href="css/bootstrap.css" rel="stylesheet" />
    <%--<script type="text/javascript" src="js/jquery.min.js"></script>--%>
    
        <script type="text/javascript" src="js/jquery-3.6.0.min.js"></script>
    <script type="text/javascript" src="https://maxcdn.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.min.js"></script>
    <link href="css/style.css" rel="stylesheet" />
    <%--<script src="js/app.js" type="text/javascript"></script>--%>
    <script type="text/javascript" src="js/stopClientCodeMobile.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">
    <style type="text/css">
        .TopHeader {
            background-image: url('image/top1bg.gif');
        }

        .card {
            margin-top: 10px;
        }

        .btnDeleteData1 {
            margin-left: 4em;
        }

        .tableData {
            margin: -.5em 0 1em 1em !important;
        }

        .modal-header {
            border-bottom: 0px;
        }

        ul.a {
            list-style-type: circle;
        }

        .pagination {
            display: -webkit-box;
            display: -ms-flexbox;
            padding-right: 0;
            list-style: none;
            border-radius: 0.25rem;
        }

        .card .card-block ul.pagination li {
            margin-right: 0;
        }

        page-link:not([disabled]):not(.disabled) {
            cursor: pointer;
        }

        .paginate_button > a.active {
            color: #fff;
            cursor: default;
            background-color: #337ab7;
            border-color: #337ab7;
        }

        .pagination > li > a, .pagination > li > span {
            position: relative;
            float: left;
            padding: 6px 12px;
            margin-left: -1px;
            line-height: 1.42857143;
            color: #337ab7;
            text-decoration: none;
            background-color: #fff;
            border: 1px solid #ddd;
        }

        .pagination > li > a {
            background: #fafafa;
            color: #666;
        }

        .pageIndex {
            padding: .3em;
        }

        .page-link {
            position: relative;
            display: block;
            padding: 0.3em 0.4em;
            font-weight: 600;
            line-height: 1.2;
            color: #3c8dbc;
            background-color: #fff;
            border: 1px solid #8a8a8a;
        }

        ul li {
            list-style-type: none;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="TopHeader">
            <table cellspacing="0" cellpadding="0" border="0" width="100%">
                <tbody>
                    <tr>
                        <td width="10%" valign="top">
                            <img id="ctl00_imglogo" src="../../../Images/logo.gif" style="border-width: 0px;">
                        </td>
                        <td width="100%">
                            <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                <tbody>
                                    <tr>
                                        <td width="100%" align="center">
                                            <span id="ctl00_lblprjname"><font size="5" color="#ffffff" face="Impact">&nbsp;Brinks </font><font size="5" color="#ffffff" face="impact"><i>e</i></font>&nbsp;<font size="5" color="#ffffff" face="Impact">Routing</font>&nbsp;<font size="3" color="#ffffff" face="Impact">v</font>&nbsp;<font size="5" color="#ffffff" face="Impact">1.5</font>&nbsp;<font size="5" color="#ffffff" face="Impact">CSC Server</font></span>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="100%" valign="bottom">
                                            <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                <tbody>
                                                    <tr>
                                                        <td width="70%">&nbsp;
                                                        </td>
                                                        <td>
                                                            <a class="LinkData" href="../../#" id="ctl00_athelp" title="Help">Help</a>
                                                        </td>
                                                        <td>
                                                            <a class="LinkData" href="../../#" id="ctl00_atcontact" title="Contact">Contact</a>
                                                        </td>
                                                        <td>
                                                            <a class="LinkData" href="../../../Logout.aspx" id="ctl00_atso" title="Sign out">Sign Out</a>
                                                        </td>
                                                        <td class="li">
                                                            <b>Login:<asp:Label runat="server" ID="lblusername"></asp:Label>
                                                            </b>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                </tbody>
            </table>
            <section class="content-header">
                  <ol class="breadcrumb">
                    <li><a class="LinkData" href="../../../default.aspx" id="btnHome" title="Go to Home">Home <i class="fa fa-home"></i> </a> &nbsp; &nbsp; <a href="#"> Stop Client Code <b>Mobile OTP</b> &nbsp; <i class="fa fa-mobile"></i> </a></li>
                  </ol>
          </section>
        </div>

        <div class="container resendOTP">
            <div class="row NonRoute">
                <div class="col-sm-9">
                    <h4>Stop Client Code Mobile OTP</h4>
                </div>
                <div class="col-sm-3 StopHeaderOption">
                   <%-- <div class="btnDeleteData btnDeleteData1">
                        <a href="#" class="icoClose" id="IsApproveAllowed" title="Approve" onclick="approveChange()"><i class="fa fa-thumbs-o-up"></i></a>
                    </div>--%>
                    <div class="">
                        <a class="button mobile" id="IsAddAllowed"><span><i class="fa  fa-mobile"></i></span>Assign Mobile</a>
                        <a title="Filter Record" id="UWflip1" class="IconA bg-c-blue btn-primary btn-sm" href="#"><i class="fa fa-search"></i></a>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-12">
                    <div class="panelSearch" id="panelSearch1">
                        <div class="box box-primary boxprimary">
                            <div class="box-body">
                                <div class="row">
                                    <div class="col-sm-12 col-xl-3">
                                        <label>Branch</label>
                                        <select id="ddlBranch1" class="form-control">
                                            <option value="">Select Branch</option>
                                        </select>
                                    </div>
                                    <div class="col-sm-12 col-xl-3">
                                        <div class="form-group">
                                            <label for="BusinessType">Billing Customer</label>
                                            <select id="ddlBilling1" name="select" class="form-control form-control-inverse">
                                                <option value="">Select BIlling Customer</option>
                                            </select>
                                        </div>
                                    </div>
                                    <div class="col-sm-12 col-xl-3">
                                        <div class="form-group">
                                            <label for="BusinessType">Service Customer</label>
                                            <select id="ddlService1" name="select" class="form-control form-control-inverse">
                                                <option value="">Select Service Customer</option>
                                            </select>
                                        </div>
                                    </div>
                                    <div class="col-sm-12 col-xl-3">
                                        <div class="form-group">
                                            <label for="EndDate">Stop Name</label>
                                            <input type="text" id="txtStopName" class="form-control" placeholder="Stop Name">
                                            <%-- <select id="ddlStop1" name="select" class="form-control">
                                                <option value="">Select Stop</option>
                                            </select>--%>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="box-footer">
                                <a class="btn btn-primary btn-sm pull-right" id="searchStopForHeader">Search</a>
                                <a class="btn btn-primary btn-sm pull-right" href="#" id="CloseSlideFlip">Close </a>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card card-table">
                <div class="card-body table-responsive cardbody" id="topOTPList">
                    <div class="tableHeight tableResponsive">
                        <table class="table table-bordered table-striped table-hover table-sticky">
                            <thead>
                                <tr>
                                    <th class="hdndisplay1">stopid</th>
                                    <th>Stop Name</th>
                                    <th>Billing Customer</th>
                                    <th>Customer.</th>
                                    <th>Branch</th>
                                    <th>Stop Desc.</th>
                                    <th>isOTPVerified</th>
                                    <th>Approve/Delete</th>
                                </tr>
                            </thead>
                            <tbody id="tbodyStopForHeader">
                                <tr>
                                    <td colspan="8" valign="bottom" style="text-align: center">No Record Found</td>
                                </tr>
                                <%-- <tr>
                                        <td>StopID</td>
                                        <td class="StopDataView"><span class="badge badge-danger">DSB0001</span></td>
                                        <td>ICICI</td>
                                        <td>Sanjeev</td>
                                        <td>Bandra</td>
                                        <td>Mumbai</td>
                                        <td class="thOTP"><div class="onoffswitch"><input type="checkbox" name="onoffswitch1" class="onoffswitch-checkbox" id="myonoffswitch1" onclick="cbChange(this, 1111)"><label class="onoffswitch-label" for="myonoffswitch1"><span class="onoffswitch-inner"></span><span class="onoffswitch-switch"></span></label></div></td>
                                        <td class="thOTP"><div class="btnDeleteData"><a href="#" class="icoClose" title="Close" onclick="approveChange(222)"><i class="fa fa-thumbs-o-up"></i></a></div></td>
                                    </tr>--%>
                            </tbody>
                        </table>
                    </div>
                </div>
                <div class="row" id="imdNavID">
                </div>
            </div>

        </div>


        <div class="container">
        </div>
        <div class="lg-modal mdmodal md-effect-1" id="ModelAssignMobile">
            <div class="box md-content">
                <div class="modelHeader">
                    <h5><span>Stop Assign Mobile</span></h5>
                    <a class="close btnModelClose" id="btnModelCloseAssignMobile"><i class="fa-close fa"></i></a>
                </div>
                <div class="box-body">
                    <div class="row">
                        <div class="col-sm-2">
                            <label>Branch</label>
                            <select id="ddlBranch" class="form-control">
                                <option value="">Select Branch</option>
                            </select>
                        </div>
                        <div class="col-sm-12 col-xl-3">
                            <div class="form-group">
                                <label for="BusinessType">Billing Customer</label>
                                <select id="ddlBilling" name="select" class="form-control form-control-inverse">
                                    <option value="">Select BIlling Customer</option>
                                </select>
                            </div>
                        </div>
                        <div class="col-sm-12 col-xl-3">
                            <div class="form-group">
                                <label for="BusinessType">Service Customer</label>
                                <select id="ddlService" name="select" class="form-control form-control-inverse">
                                    <option value="">Select Service Customer</option>
                                </select>
                            </div>
                        </div>
                        <div class="col-sm-2">
                            <label>Stop</label>
                            <select id="ddlStop" class="form-control">
                                <option value="">Select Stop</option>
                            </select>
                        </div>
                        <div class="col-sm-2">
                            <label>&nbsp;</label><br />
                            <a class="button mobile btnSearchMobile"><span><i class="fa fa-search"></i></span>Search Now</a>
                        </div>
                    </div>
                    <div class="stausHead1">
                        
                        <h5><input id="chkMobileAssign" type="checkbox" onclick="cbChangeMobile(this)"> <label for="myCheckbox"> Mobile Assign</label>  <label id="lblStopMobile"></label></h5>
                        <div class="tableAssignForm tableResponsive1">
                            <table class="table table-bordered table-striped table-sticky rowdisabled" id="tableAssignMobile">
                                <thead>
                                    <tr>
                                        <th>Select</th>
                                        <th class="hdndisplay1">BranchID</th>
                                        <th class="hdndisplay1">BillingID</th>
                                        <th class="hdndisplay1">ServiceID</th>
                                        <th class="hdndisplay1">StopID</th>
                                        <th class="hdndisplay1">StopClientCodeID</th>
                                        <th class="hdndisplay1">ClientCodeID</th>
                                        <th>ClientCode</th>
                                        <th class="hdndisplay1">isMobile1Exists</th>
                                        <th class="hdndisplay1">isMobile2Exists</th>
                                        <th class="hdndisplay1">isMobile3Exists</th>
                                        <th class="hdndisplay1">isMobile4Exists</th>
                                        <th>Person 1</th>
                                        <th>Mobile 1.</th>
                                        <th>Person 2.</th>
                                        <th>Mobile 2.</th>
                                        <th>Person 3.</th>
                                        <th>Mobile 3.</th>
                                        <th>Person 4.</th>
                                        <th>Mobile 4.</th>
                                    </tr>
                                </thead>
                                <tbody id="tbodyStopAssignMobile">
                                    <tr>
                                        <td colspan="20" valign="bottom" style="text-align: center">No Record Found</td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                        <h5><input id="chkEmailAssign" type="checkbox" onclick="cbChangeEmail(this)"> <label for="myCheckbox2"> Email Assign</label> <label id="lblStopEmail"></label></h5>
                        <div class="tableAssignForm tableResponsive1">
                            <table class="table table-bordered table-striped table-sticky rowdisabled" id="tableAssignEmail">
                                <thead>
                                    <tr>
                                        <th>Select</th>
                                        <th class="hdndisplay1">BranchID</th>
                                        <th class="hdndisplay1">BillingID</th>
                                        <th class="hdndisplay1">ServiceID</th>
                                        <th class="hdndisplay1">StopID</th>
                                        <th class="hdndisplay1">StopClientCodeID</th>
                                        <th class="hdndisplay1">ClientCodeID</th>
                                        <th>ClientCode</th>
                                        <th class="hdndisplay1">isEmail1Exists</th>
                                        <th class="hdndisplay1">isEmail2Exists</th>
                                        <th class="hdndisplay1">isEmail3Exists</th>
                                        <th class="hdndisplay1">isEmail4Exists</th>
                                        <th>Email 1.</th>
                                        <th>Email 2.</th>
                                        <th>Email 3.</th>
                                        <th>Email 4.</th>
                                    </tr>
                                </thead>
                                <tbody id="tbodyStopAssignEmail">
                                    <tr>
                                        <td colspan="16" valign="bottom" style="text-align: center">No Record Found</td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
                <div class="box-footer">
                    <a href="javascript:;" class="btn btn-primary btn-sm" id="submitStopAssignMobile">Submit</a>
                </div>
            </div>
        </div>

        <div class="lg-modal md-modal md-effect-1" id="ModelOTPVerify">
            <div class="box md-content">
                <div class="modelHeader">
                    <h5><span>OTP Verify Mobile</span></h5>
                    <a class="close btnModelCloseOTP"><i class="fa-close fa"></i></a>
                </div>
                <div class="box-body">
                    <div class="row">
                        <div class="col-sm-3">
                            <label>Mobile No.</label>
                            <input type="text" id="txtMobileOTPVerify" class="form-control" placeholder="Mobile No." value="" onkeypress="return isNumber(event)" />
                        </div>
                        <div class="col-sm-3">
                            <label>&nbsp;</label><br />
                            <a class="button searchButton btnSearchOTPVerify"><span><i class="fa fa-search"></i></span>Search by Mobile</a>
                        </div>
                    </div>
                    <div class="tableAssign stausHead1">
                        <h5>Mobile Status</h5>
                        <div class="tableAssignForm tableResponsive1">
                            <table class="table table-bordered table-striped table-sticky">
                                <thead>
                                    <tr>
                                        <th class="">seq</th>
                                        <th class="hdndisplay1">StopClientCodeMobileHeaderId</th>
                                        <th class="hdndisplay1">stopid</th>
                                        <th class="hdndisplay1">stopClientCodeMobileOPTId</th>
                                        <th>stopname</th>
                                        <th>Client Code</th>
                                        <th>Person Name</th>
                                        <th>Mobile No</th>
                                        <th class="thOTP">OTP</th>
                                        <th>Resend</th>
                                        <th class="thOTP">isVerified</th>
                                    </tr>
                                </thead>
                                <tbody id="tbodyOTPVerifyMobile">
                                </tbody>
                            </table>
                        </div>
                        <h5>Email Status</h5>
                        <div class="tableAssignForm tableResponsive1">
                            <table class="table table-bordered table-striped table-sticky">
                                <thead>
                                    <tr>
                                        <th class="">seq</th>
                                        <th class="hdndisplay1">StopClientCodeEmailHeaderId</th>
                                        <th class="hdndisplay1">stopid</th>
                                        <th class="hdndisplay1">stopClientCodeEmailOPTId</th>
                                        <th>stopname</th>
                                        <th>Client Code</th>
                                        <th>Email</th>
                                        <th class="thOTP">OTP</th>
                                        <th>Resend</th>
                                        <th class="thOTP">isVerified</th>
                                    </tr>
                                </thead>
                                <tbody id="tbodyOTPVerifyEmail">
                                    <tr>
                                        <td colspan="10" valign="bottom" style="text-align: center">No Record Found</td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="lg-modal md-modal md-effect-4" id="ModelApproveWindow">
            <div class="box md-content">
                <div class="modelHeader">
                    <h5><span><b>Approve/Reject </b>&nbsp;</span></h5>
                    <a class="close btnModelClose CloseApproveWindow"><i class="fa-close fa"></i></a>
                </div>
                <div class="box-body">
                    <div class="row">
                        <div class="col-sm-3">
                            <label>Mobile No.</label>
                            <input type="text" id="txtApproveReject" class="form-control" placeholder="Mobile No." value="" onkeypress="return isNumber(event)" />
                        </div>
                        <div class="col-sm-3">
                            <label>&nbsp;</label><br />
                            <a class="button searchButton btnSearchApproveReject"><span><i class="fa fa-search"></i></span>Search Now</a>
                        </div>
                    </div>
                    <div class="tableAssign stausHead1">
                        <h5>Mobile Approve/Reject</h5>
                        <div class="tableAssignForm tableResponsive1">
                            <table class="table table-bordered tableApproveReject table-striped table-sticky">
                                <thead>
                                    <tr>
                                        <th></th>
                                        <th class="">seq</th>
                                        <th class="hdndisplay1">StopClientCodeMobileHeaderId</th>
                                        <th class="hdndisplay1">stopid</th>
                                        <th class="hdndisplay1">stopClientCodeMobileOPTId</th>
                                        <th>stopname</th>
                                        <th>Client Code</th>
                                        <th>Person Name</th>
                                        <th>Mobile No</th>
                                        <th class="thOTP">Approve/Reject</th>
                                    </tr>
                                </thead>
                                <tbody id="tbodyMobileApprove">
                                </tbody>
                            </table>
                        </div>
                        <h5>Email Approve/Reject</h5>
                        <div class="tableAssignForm tableResponsive1">
                            <table class="table table-bordered tableApproveRejectEmail table-striped table-sticky">
                                <thead>
                                    <tr>
                                        <th></th>
                                        <th class="">seq</th>
                                        <th class="hdndisplay1">StopClientCodeMobileHeaderId</th>
                                        <th class="hdndisplay1">stopid</th>
                                        <th class="hdndisplay1">stopClientCodeMobileOPTId</th>
                                        <th>stopname</th>
                                        <th>Client Code</th>
                                        <th>Email</th>
                                        <th class="thOTP">Approve/Reject</th>
                                    </tr>
                                </thead>
                                <tbody id="tbodyEmailApprove">
                                    <tr>
                                        <td colspan="10" valign="bottom" style="text-align: center">No Record Found</td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
                <div class="box-footer">
                    <a class="button searchButton rejectButton icoReject pull-right" title="Reject"><span><i class="fa fa-thumbs-o-down"></i></span>Reject</a>
                    <a class="button searchButton icoApprove btnApproveData pull-right" title="Approve"><span><i class="fa fa-thumbs-o-up"></i></span>Approve</a>

                </div>
            </div>
        </div>

        <div class="lg-modal md-modal md-effect-4" id="ApproveRejectDataView">
            <div class="box md-content">
                <div class="modelHeader">
                    <h5><span><b>Approve Reject Data Status</b> &nbsp;</span></h5>
                    <a class="close btnModelClose CloseApproveRejectView"><i class="fa-close fa"></i></a>
                </div>
                <div class="box-body row stausHead">
                    <h5>Mobile Status</h5>
                    <div class="col-sm-12 tableResponsive1">
                        <table class="table table-bordered table-striped table-sticky">
                            <thead>
                                <tr>
                                    <th>Stop Name</th>
                                    <th>Client Code.</th>
                                    <th>Status</th>
                                </tr>
                            </thead>
                            <tbody id="tbodyApproveRejectStatus">
                            </tbody>
                        </table>
                    </div>
                    <h5>Email Status</h5>
                    <div class="col-sm-12 tableResponsive1">
                        <table class="table table-bordered table-striped table-sticky">
                            <thead>
                                <tr>
                                    <th>Stop Name</th>
                                    <th>Client Code.</th>
                                    <th>EmailID</th>
                                    <th>Status</th>
                                </tr>
                            </thead>
                            <tbody id="tbodyApproveRejectStatusEmail">
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>

        <div class="lg-modal md-modal md-effect-4" id="ModelDeleteWindow">
            <div class="box md-content mdcontent">
                <div class="modelHeader">
                    <h5><span><b>Delete/Replace Record </b>&nbsp;</span></h5>
                    <a class="close btnModelClose CloseDeleteWindow"><i class="fa-close fa"></i></a>
                </div>
                <div class="box-body">
                    <div class="row">
                        <div class="col-sm-3">
                            <label>Mobile No.</label>
                            <input type="text" id="txtDeleteReject" class="form-control" placeholder="Mobile No." value="" onkeypress="return isNumber(event)" />
                        </div>
                        <div class="col-sm-3">
                            <label>&nbsp;</label><br />
                            <a class="button searchButton btnSearchDelete"><span><i class="fa fa-search"></i></span>Search Now</a>
                        </div>
                    </div>
                    <div class="tableAssign stausHead1">
                        <h5>Mobile Data</h5>
                        <div class="tableAssignForm tableResponsive1">
                            <table class="table table-bordered tableDelete table-striped table-sticky">
                                <thead>
                                    <tr>
                                        <th>Select</th>
                                        <th class="hdndisplay1">StopClientCodeMobileHeaderId</th>
                                        <th class="hdndisplay1">stopid</th>
                                        <th class="hdndisplay1">stopClientCodeMobileOPTId</th>
                                        <th class="hdndisplay1">stopclientcodeid</th>
                                        <th class="hdndisplay1">clientcodeid</th>
                                        <th>stopname</th>
                                        <th>Client Code</th>
                                        <th>Person Name</th>
                                        <th>Mobile No</th>
                                        <th>SEQ</th>
                                        <th>isReplacement</th>
                                        <th>Replacement Person</th>
                                        <th>Replacement Mobile</th>
                                        <th></th>
                                    </tr>
                                </thead>
                                <tbody id="tbodyMobileDelete">
                                </tbody>
                            </table>
                        </div>
                        <h5>Email Data</h5>
                        <div class="tableAssignForm tableResponsive1">
                            <table class="table table-bordered tableDeleteEmail table-striped table-sticky">
                                <thead>
                                    <tr>
                                        <th>Select</th>
                                        <th class="hdndisplay1">StopClientCodeMobileHeaderId</th>
                                        <th class="hdndisplay1">stopid</th>
                                        <th class="hdndisplay1">stopClientCodeMobileOPTId</th>
                                        <th class="hdndisplay1">stopclientcodeid</th>
                                        <th class="hdndisplay1">clientcodeid</th>
                                        <th>stopname</th>
                                        <th>Client Code</th>
                                        <th>SEQ</th>
                                        <th>Email</th>
                                        <th>isReplacement</th>
                                        <th>Replacement Email</th>
                                        <th></th>
                                    </tr>
                                </thead>
                                <tbody id="tbodyEmailDelete">
                                    <tr>
                                        <td colspan="15" valign="bottom" style="text-align: center">No Record Found</td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
                <div class="box-footer">
                    <a class="button searchButton rejectButton icoDeleteRecord pull-right" title="Delete Now"><span><i class="fa fa-close"></i></span>Delete/Replace</a>
                </div>
            </div>
        </div>
        <div class="lg-modal md-modal md-effect-4" id="deletedDataView">
            <div class="box md-content">
                <div class="modelHeader">
                    <h5><span><b>Deleted Data Status</b> &nbsp;</span></h5>
                    <a class="close btnModelClose CloseDeletedDataView"><i class="fa-close fa"></i></a>
                </div>
                <div class="box-body row stausHead">
                    <h5>Mobile Status</h5>
                    <div class="col-sm-12 tableResponsive1">
                        <table class="table table-bordered table-striped table-sticky">
                            <thead>
                                <tr>
                                    <th>Stop Name</th>
                                    <th>Client Code.</th>
                                    <th>SEQ.</th>
                                    <th>Personname</th>
                                    <th>Mobile No</th>
                                    <th>Replace Contact Person</th>
                                    <th>Replace Mobile No.</th>
                                    <th>Status</th>
                                </tr>
                            </thead>
                            <tbody id="tbodydeletedStatus">
                            </tbody>
                        </table>
                    </div>
                    <h5>Email Status</h5>
                    <div class="col-sm-12 tableResponsive1">
                        <table class="table table-bordered table-striped table-sticky">
                            <thead>
                                <tr>
                                    <th>Stop Name</th>
                                    <th>Client Code.</th>
                                    <th>SEQ.</th>
                                    <th>Email</th>
                                    <th>Replace EmailID</th>
                                    <th>Status</th>
                                </tr>
                            </thead>
                            <tbody id="tbodydeletedStatusEmail">
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
        <div class="lg-modal md-modal md-effect-4" id="ModelStopDataView">
            <div class="box md-content">
                <div class="modelHeader">
                    <%--<span id="modelDataViewHead">DSB0003</span>--%>
                    <h5><b>Mobile Stop Data View </b>&nbsp;</h5>
                    <a class="close btnModelClose CloseStopDetail"><i class="fa-close fa"></i></a>
                </div>
                <div class="box-body row stausHead">
                    <h5>Mobile Data</h5>
                    <div class="col-sm-12 tableResponsive1">
                        <table class="table table-bordered table-striped table-sticky">
                            <thead>
                                <tr>
                                    <th class="hdndisplay1">StopClientCodeMobileHeaderId</th>
                                    <th class="hdndisplay1">stopid</th>
                                    <th>Stop Name</th>
                                    <th>Stop Desc</th>
                                    <th>Client Code.</th>
                                    <th>SEQ.</th>
                                    <th>personname</th>
                                    <th>Mobile No</th>
                                    <th>Status</th>
                                    <th>isOTPVerified</th>
                                </tr>
                            </thead>
                            <tbody id="tbodyStopCLientCodeMobileData">
                            </tbody>
                        </table>
                    </div>
                    <h5>Email Data</h5>
                    <div class="col-sm-12 tableResponsive1">
                        <table class="table table-bordered table-striped table-sticky">
                            <thead>
                                <tr>
                                    <th class="hdndisplay1">StopClientCodeMobileHeaderId</th>
                                    <th class="hdndisplay1">stopid</th>
                                    <th>Stop Name</th>
                                    <th>Stop Desc</th>
                                    <th>Client Code.</th>
                                    <th>SEQ.</th>
                                    <th>Email</th>
                                    <th>Status</th>
                                    <th>isOTPVerified</th>
                                </tr>
                            </thead>
                            <tbody id="tbodyStopClientCodeEmailData">
                                <tr>
                                    <td colspan="10" valign="bottom" style="text-align: center">No Record Found</td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>

        <div class="md-overlay"></div>
        <input type="hidden" id="txtPagination" class="form-control" value="40"/>
        <script type="text/javascript">
            function isNumber(evt) {
                var txt = String.fromCharCode(evt.which);
                if (!txt.match("[0-9]")) {
                    return false;
                }
            }
            function isValidText(evt) {
                var txt = String.fromCharCode(evt.which);
                if (!txt.match("[a-zA-Z ]")) {
                    return false;
                }
            }
            function isvalidEmail(current) {
                debugger;
                var email = $(current).val();
                if (/^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$/.test(email)) {
                    return (true)
                }
                else {
                     $(current).val('');
                }
                alert("You have entered an invalid email address!");
                return (false)
            }
            function isvalidMobile(current) {
                debugger;
                var mobile = $(current).val();
                if (!mobile.match("[0-9]")) {
                    return false;
                }
                if ($(current).val().length < 10) {
                    alert("Invalid Number");
                    $(current).val('');
                    return false;
                }
            }
            function isPhoneNumber(current, evt) {
                var txt = String.fromCharCode(evt.which);
                var chkTXT = $(current).val().slice(0, 1);
                if (chkTXT == "0") {
                    alert("Enter a valid Mobile No.");
                    $(current).val('');
                    return false;
                }
                if (!txt.match("[0-9]")) {
                    return false;
                }
                if ($(current).val().length > 9) {
                    alert("Mobile No. Not be more than 10 number");
                    return false;
                }
            }

            $('a#searchStopForHeader').click(function () {
                searchStopForHeader_OTP();
            });
            function cbChange(cb, stopid) {
                var mobile = "";
                var checkboxID = cb.id;
                if (cb.checked == true) {
                    $("#" + checkboxID + "").prop('checked', false);
                    BindOTPVerifyMobile(stopid, mobile);
                    $("#ModelOTPVerify").addClass("md-show");
                }
                else {
                }
            }

            function cbChangeMobile(check) {
                if (check.checked == true) {
                    $("#tableAssignMobile").removeClass("rowdisabled");
                }
                else {
                    $(".chcktblsMobile").prop('checked', false);
                    $("#tableAssignMobile").removeClass("rowdisabled");
                    $("#tableAssignMobile").addClass("rowdisabled");    

                }
            }
            
            function cbChangeEmail(check) {
                if (check.checked == true) {
                    $("#tableAssignEmail").removeClass("rowdisabled");
                }
                else {
                    $(".chcktblsEmail").prop('checked', false);
                    $("#tableAssignEmail").removeClass("rowdisabled");
                    $("#tableAssignEmail").addClass("rowdisabled");

                }
            }


            $("a#UWflip1").click(function () {
                $("#panelSearch1").slideToggle("fast");
            });
            $("a#CloseSlideFlip").click(function () {
                $("#panelSearch1").slideToggle("fast");
            });
            //function approveChange(id) {
            //    $("#ModelApproveWindow").addClass("md-show");
            //}
            $('a#submitStopAssignMobile').click(function () {
                submitStopAssignMobile();
            });

            $('a.icoReject').click(function () {
                icoRejectAll();
            });

            $('a.icoDeleteRecord').click(function () {
                icoDeleteAll();
            });

            $('a.icoApprove').click(function () {
                icoApproveAll();
            });

            $('a.btnSearchMobile').click(function () {
                searchStopAssignMobile();
                $("#chkEmailAssign").prop('checked', false);
                $("#chkMobileAssign").prop('checked', false);
                 $("#tableAssignMobile").removeClass("rowdisabled");
                 $("#tableAssignMobile").addClass("rowdisabled");
                 $("#tableAssignEmail").removeClass("rowdisabled");
                 $("#tableAssignEmail").addClass("rowdisabled");
            });
            $('a.btnSearchOTPVerify').click(function () {
                searchStopOTPVerify();
            });

            $('a.CloseDeleteWindow').click(function () {
                $("#ModelDeleteWindow").removeClass("md-show");
            });

            $('a.btnSearchDelete').click(function () {
                searchDeleteData();
            });
            $('a.btnSearchApproveReject').click(function () {
                searchApproveRejectData();
            });
            $('a.CloseApproveWindow').click(function () {
                $("#ModelApproveWindow").removeClass("md-show");
            });
            $('a.CloseStopDetail').click(function () {
                $("#ModelStopDataView").removeClass("md-show");
            });
            $('a.CloseApproveRejectView').click(function () {
                $("#ApproveRejectDataView").removeClass("md-show");
                $("#ModelApproveWindow").addClass("md-show");
            });


            $('a.CloseDeletedDataView').click(function () {
                //-----
                $("#deletedDataView").removeClass("md-show");
                $("#ModelDeleteWindow").addClass("md-show");
            });

            $('a.btnModelCloseOTP').click(function () {
                $("#ModelOTPVerify").removeClass("md-show");
                // bindStopClientCodeData();
                searchStopForOTP_Header();
            });
            $('a#btnModelCloseAssignMobile').click(function () {
                $("#ModelAssignMobile").removeClass("md-show");

                // bindStopClientCodeData();
                searchStopForOTP_Header();
            });
            //$('#tbodyStopForHeader').on('click', 'tr td.StopDataView', function (e) {
            //    e.stopPropagation();
            //    e.preventDefault();
            //    $("#ModelStopDataView").addClass("md-show");
            //})
            
            $('a.mobile').click(function () {
                $("#ModelAssignMobile").addClass("md-show");
            });
        </script>
        <div class="StopLoaderGIF"></div>
    </form>
</body>
</html>


<%--return -1 and 2--%>

<%--tblStopClientCodeEmailOTP
tblStopClientCodeEmailHeader
tblStopClientCodeOTP_SMS--%>