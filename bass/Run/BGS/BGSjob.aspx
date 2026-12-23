<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BGSjob.aspx.cs" Inherits="Run_BGS_BGSjob" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>BGS Job</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link href="css/bootstrap.css" rel="stylesheet" />
    <link rel="stylesheet" href="//code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css">
    <script type="text/javascript" src="https://code.jquery.com/jquery-1.12.4.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.12.1/jquery-ui.js"></script>
    <%--<script type="text/javascript" src="js/jquery-3.6.0.min.js"></script>--%>
    <script type="text/javascript" src="https://maxcdn.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.min.js"></script>
    <link href="css/style.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">
    <script type="text/javascript">
        $(function () {
            $(".datepicker").datepicker({ dateFormat: 'dd-mm-yy' });
        });
    </script>
    <style type="text/css">
        .TopHeader {
            background-image: url('images/top1bg.gif');
        }

        .img-thumbnail {
            display: inline-block;
            height: 80px !important;
            width: 80px !important;
            padding: 4px;
            line-height: 1.42857143;
            background-color: #fff;
            border: 1px solid #afadad;
            border-radius: 4px;
            -webkit-transition: all .2s ease-in-out;
            -o-transition: all .2s ease-in-out;
            transition: all .2s ease-in-out;
        }
        .card {
            margin-top: 3px !important;
        }
        a.icoBtn {
            background-color: #202938;
        }

        .table-scroll {
            position: relative;
            width: 100%;
            z-index: 1;
            margin: unset;
            overflow: auto;
            height: 350px;
        }

            .table-scroll table {
                width: 100%;
                margin: auto;
                border-collapse: separate;
                border-spacing: 0;
            }

        .table-wrap {
            position: relative;
        }

        .table-scroll th,
        .table-scroll td {
            padding: 2px 5px;
            font-size: .9em !important;
            vertical-align: top;
        }

        .table-scroll thead th {
            background: #333;
            color: #fff;
            position: -webkit-sticky;
            position: sticky;
            top: 0;
        }

        .table-scroll1 thead th {
            background: #333;
            color: #fff;
            position: -webkit-sticky;
            position: sticky;
            top: 0;
        }

        .headTable > tbody > tr > td > a {
            color: #FFF !important;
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
                            <img id="ctl00_imglogo" src="../../Images/logo.gif" style="border-width: 0px;">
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
                                            <table cellspacing="2" cellpadding="1" class="headTable" border="0" width="100%">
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
                                                            <a class="LinkData" href="../../logout.aspx" id="ctl00_atso" title="Sign out">Sign Out</a>
                                                        </td>
                                                        <td style="color: #FFF !important">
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
                    <li><a class="LinkData" href="../../default.aspx" id="btnHome" title="Go to Home">Home <i class="fa fa-home"></i> </a> &nbsp; &nbsp; <a href="#"> <b>BGS JOB</b> &nbsp; <i class="fa fa-mobile"></i> </a></li>
                  </ol>
          </section>
        </div>


        <div class="container-fluid" style="margin-bottom:1em">
            <div class="row">
                <div class="card card-stats goldBG">
                   <%-- <div class="card-header card-header-warning card-header-icon">
                        <div class="card-icon">
                            <img src="images/job.png" width="45" height="50" />
                        </div>

                        <h5 class="JobHead"> <span style="color:#000; margin-right:1em;"><label for="vehicle1">WMS Migrate Pending Jobs <a id="searchWMSMigratedJOB"> <span class="badge badge-danger" id="wmsPendingCount">0</span></a></label></span>                                           
                            <a class="button mobile AddJob"><span><i class="fa fa-user" style="margin-right: 2em;"></i></span>Add Job</a> <a class="button mobile" href="../TR/traddorder.aspx?flg=3"><span><i class="fa fa-user-circle" style="margin-right: 1.5em;"></i></span>Assign Job to Route</a>  <a style="margin-left: .2em;" title="Filter Record" id="UWflip1" class="IconA bg-c-blue btn-primary btn-sm" href="#"><i class="fa fa-search"></i></a></h5>
                    </div>--%>
                     <div class="row">
                        <div class="col-sm-8">
                            <h5 class="JobHead" style="font-size: 1.2em;"> 
                                 <span style="color:#000; margin-right:1em;"><label for="vehicle1">WMS Pending Jobs <a href="#" id="searchWMSMigratedJOB"> <span class="badge badge-danger" id="wmsPendingCount">0</span></a></label></span>
                                 <span style="color:#000; margin-right:1em;"><label for="vehicle1">Not assigned in Route <a href="#" id="searchWMSNotAssignRouteJOB"> <span class="badge badge-danger" id="wmsNotAssignCount">0</span></a></label></span>
                            </h5>
                        </div>
                         <div class="col-sm-4">
                           <h5 class="JobHead">                                         
                            <a class="button mobile AddJob"><span><i class="fa fa-user" style="margin-right: 2em;"></i></span>Add Job</a> <a class="button mobile" href="../TR/traddorder.aspx?flg=3"><span><i class="fa fa-user-circle" style="margin-right: 1.5em;"></i></span>Assign Job to Route</a>  <a style="margin-left: -1em;" title="Filter Record" id="UWflip1" class="IconA bg-c-blue btn-primary btn-sm" href="#"><i class="fa fa-search"></i></a></h5>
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
                                                <select id="ddlSearchBranch" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                             <div class="col-sm-12 col-xl-3">                                                
                                                    <label for="CDPReason">Billing Customer <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                    <select id="ddlSearchBilling" name="select" class="form-control form-control-inverse">
                                                        <option value="">--Select--</option>
                                                    </select>
                                           </div>
                                            <div class="col-sm-12 col-xl-2">
                                                <div class="form-group">
                                                    <label for="BusinessType">JOB ID</label>
                                                    <input type="text" id="txtSearchJobID" class="form-control" placeholder="JOB ID" />
                                                </div>
                                            </div>
                                            <div class="col-sm-12 col-xl-2">
                                                <div class="form-group">
                                                    <label for="BusinessType">Job Type</label>
                                                    <select id="ddlSearchJobType" name="select" class="form-control form-control-inverse">
                                                        <option value="">--Select--</option>
                                                        <option value="PICKUP">PICKUP</option>
                                                        <option value="DELIVERY">DELIVERY</option>
                                                        <option value="TRANSFER">TRANSFER</option>
                                                    </select>
                                                </div>
                                            </div>
                                            <div class="col-sm-12 col-xl-2">
                                                <div class="form-group">
                                                    <label for="BusinessType">Commodity</label>
                                                    <select id="ddlSearchCommodity" name="select" class="form-control form-control-inverse">
                                                        <option value="">--Select--</option>
                                                    </select>
                                                </div>
                                            </div>
                                            <div class="col-sm-12 col-xl-3">
                                                <div class="form-group">
                                                    <label for="EndDate">Job From Date (dd-mm-yyyy) </label>
                                                    <input type="text" id="txtJobFromDate" class="datepicker form-control" />
                                                </div>
                                            </div>
                                            <div class="col-sm-12 col-xl-3">
                                                <div class="form-group">
                                                    <label for="EndDate">Job To Date (dd-mm-yyyy) </label>
                                                    <input type="text" id="txtToFromDate" class="datepicker form-control" />
                                                </div>
                                            </div>
                                            <div class="col-sm-12 col-xl-3">
                                                <div class="form-group">
                                                    <label for="BusinessType">Status</label>
                                                    <select id="ddlSearchStatus" name="select" class="form-control form-control-inverse">
                                                        <option value="">Select</option>
                                                    </select>
                                                </div>
                                            </div>
                                            <div class="col-sm-12 col-xl-3">
                                                <div class="form-group">
                                                    <label for="BusinessType">Data Entry From</label>
                                                    <select id="ddlEntryfrom" name="select" class="form-control form-control-inverse">
                                                        <option value="All">All</option>
                                                        <option value="Portal">Portal</option>
                                                        <option value="PDA">PDA</option>
                                                    </select>
                                                </div>
                                            </div>
                                            <div class="col-sm-12 col-xl-3">
                                                <div class="form-group"><br />
                                                      <input type="checkbox" id="isWMSMigratedJOB" name="isWMSMigratedJOB" value="1">
                                                       <label for="vehicle1">WMS Migrate Jobs</label>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="box-footer">
                                        <a class="btn btn-primary btn-sm pull-right" id="searchBGSJobData">Search</a>
                                        <a class="btn btn-primary btn-sm pull-right" href="#" id="CloseSlideFlip">Close </a>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="card-body table-responsive cardbody"">
                        <div class="tableHeight tableResponsive1" id="topOTPList1">
                            <table class="table table-bordered table-striped table-hover table-sticky">
                                <thead>
                                    <tr>
                                        <th>&nbsp;</th>
                                        <th>Job</th>
                                        <th>Branch</th>
                                        <th>Customer</th>
                                        <th>BilltoCustomer</th>
                                        <th>JobType.</th>
                                        <th>JobDate</th>
                                        <th>Status</th>
                                        <th>RT#</th>
                                        <th>Rundate</th>
                                        <th>Commodity</th>
                                        <th>SubCommodity</th>
                                        <th class="hdndisplay1">State</th>
                                        <th class="hdndisplay1">City</th>
                                        <th>Address</th>
                                        <th>EntryFrom</th>
                                        <th class="hdndisplay1">PinCode</th>
                                        <th>Location</th>
                                        <th id="thJobIcon"></th>
                                    </tr>
                                </thead>
                                <tbody id="tbodyJobListData">
                                    <tr>
                                        <td colspan="17" align="center">No Record Found</td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>

                    </div>
                </div>

            </div>
        </div>


        <div class="md-modal md-effect-1" id="ModelAddJob">
            <div class="box md-content">
                <div class="modelHeader">
                    <h5 id="modelHeader"></h5>
                    <a class="close btnModelClose"><i class="fa-close fa"></i></a>
                </div>
                <div class="box-body">
                    <section id="tabs">
                        <nav>
                            <div class="nav nav-tabs nav-fill" id="nav-tab" role="tablist">
                                <a class="nav-item nav-link active" id="nav_One" data-toggle="tab" href="#nav_pickup" role="tab" aria-controls="nav_pickup" aria-selected="true">Pickup</a>
                                <a class="nav-item nav-link" id="nav_Two" data-toggle="tab" href="#nav_Delivery" role="tab" aria-controls="nav_Delivery" aria-selected="false">Delivery</a>
                                <a class="nav-item nav-link disabledbtn" id="nav_Three" data-toggle="tab" href="#nav_Transfer" role="tab" aria-controls="nav_Transfer" aria-selected="false">Transfer</a>
                            </div>
                        </nav>
                        <div class="tab-content px-sm-0" id="nav-tabContent">
                            <div class="tab-pane fade show active" id="nav_pickup" role="tabpanel" aria-labelledby="nav_One">
                                <div class="row">
                                    <div class="row col-sm-6">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Branch <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlPickupBranch" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Billing Customer <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlPickupBilling" name="select" class="form-control form-control-inverse">
                                                    <option value="-1">Not Applicable</option>
                                                </select>
                                            </div>
                                        </div>
                                        <div class="col-sm-9 form-group">
                                                 <label for="BillingCustomer">Pickup Customer <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlPickupCustomer" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select> 
                                            </div>
                                            <div class="col-sm-3 form-group">
                                               <label for="CDPReason">&nbsp;</label>
                                            <a class="button mobile addPickupCustomer" href="javascript:;" id="#" style="margin-left: -1em;"><span><i class="fa  fa-user" style="margin-right: .2em;"></i></span> Add</a>
                                            </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="BillingCustomer">State <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlPickupState" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">City <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlPickupCity" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Location </label>
                                                <select id="ddlPickupLocation" name="select" class="form-control form-control-inverse">
                                                    <option value="0">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row col-sm-6">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Address <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <textarea id="txtPickupAddress" class="form-control addNumLength" name="w3review" rows="2" placeholder="Pickup Address" cols="40"></textarea>
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Pincode <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <input type="text" id="txtPickupPincode" onkeypress="return isNumber(event)" class="form-control numLength" placeholder="PinCode" />
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Pickup Date (dd-mm-yyyy) <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <input type="text" class="datepicker form-control" placeholder="dd-mm-yyyy" id="txtPickupDate">
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Route</label>
                                                <select id="ddlPickupRoute" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Customer Ref NO.</label>
                                                <input type="text" id="txtPickupCustomerRef" class="form-control" placeholder="Customer Ref No." />
                                            </div>
                                        </div>
                                         <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Shipment #</label>
                                                <input type="text" class="form-control" placeholder="Shipment #" id="txtPickupMOBNo">
                                            </div>
                                        </div>
                                    </div>
                                
                                        <div class="col-sm-6">
                                        <div class="form-group disable">
                                            <label for="CDPReason">&nbsp;</label><br />
                                            <a class="button mobile" href="javascript:;" id="btnPickupSaveData"><span><i class="fa  fa-database" style="margin-left: -.2em;"></i></span> Submit Pickup</a>
                                            <a class="button mobile disabledbtn" href="javascript:;" id="btnAddNewPickup"><span><i class="fa  fa-database" style="margin-left: -.2em;"></i></span> Add New Pickup</a>
                                        
                                        </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <div class="resultData" id="lblPickupResult">&nbsp;</div>
                                        </div>
                              
                                </div>
                            </div>
                            <div class="tab-pane fade" id="nav_Delivery" role="tabpanel" aria-labelledby="nav_Two">
                                <div class="row">
                                    <div class="row col-sm-6">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Branch <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlDeliveryBranch" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="BillingCustomer">Commodity <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlDeliveryCommodity" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Sub Commodity <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlDeliverySubCommodity" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Billing Customer <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlDeliveryBilling" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                        
                                        <div class="col-sm-9 form-group">
                                                 <label for="BillingCustomer">Delivery Customer <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlDeliveryCustomer" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select> 
                                            </div>
                                            <div class="col-sm-3 form-group">
                                               <label for="CDPReason">&nbsp;</label>
                                            <a class="button mobile addDeliveryCustomer" href="javascript:;" id="btnaddcustomer" style="margin-left: -1em;"><span><i class="fa  fa-user" style="margin-right: .2em;"></i></span> Add</a>
                                            </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">State <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlDeliveryState" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">City <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlDeliveryCity" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Location</label>
                                                <select id="ddlDeliveryLocation" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                        <div class="col-sm-6 form-group">
                                                <label for="CDPReason">Pincode <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <input type="text" id="txtDeliveryPincode" onkeypress="return isNumber(event)" class="form-control numLength" placeholder="PinCode" />
                                            </div>
                                         <div class="col-sm-6 form-group">
                                                <label for="CDPReason">Declare Value</label>
                                                <input type="text" id="txtDeliverydeclaredvalue" onkeypress="return isNumberDec(this,event)" class="form-control" placeholder="Value" />
                                            </div>
                                    </div>

                                    <div class="row col-sm-6">                                   
                                            <div class="col-sm-6 form-group">
                                                <label for="CDPReason">Qty. <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <input type="text" id="txtDeliveryQTY" onkeypress="return isNumberDec(this,event)" class="form-control" placeholder="Qty." />
                                            </div>
                                             <div class="col-sm-6 form-group">
                                                <label for="CDPReason">Qty Type <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlDeliveryQtyType" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                           <div class="col-sm-6 form-group">
                                                <label for="CDPReason">Gross Weight <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <input type="text" id="txtDeliveryGrossWeight" class="form-control" onkeypress="return isNumberDec(this,event)" placeholder="Weight" />
                                            </div>
                                            <div class="col-sm-6 form-group">
                                                <label for="CDPReason">Unit <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlDelivedryUnit" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                    
                                            <div class="col-sm-6 form-group">
                                                <label for="CDPReason">Net Weight <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <input type="text" id="txtNetWeight" class="form-control" onkeypress="return isNumberDec(this,event)" placeholder="Weight" />
                                            </div>
                                            <div class="col-sm-6 form-group">
                                                <label for="CDPReason">Unit <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlNetUnit" name="select" class="form-control form-control-inverse disabledSwitch">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Address <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <textarea id="txtDeliveryAddress" name="w3review" class="form-control addNumLength" rows="4" cols="20" placeholder="Delivery Address"></textarea>
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Delivery Date  (dd-mm-yyyy) <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <input type="text" class="datepicker form-control" placeholder="dd-mm-yyyy" id="txtDeliveryDate">
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Delivery Type <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <span class="spanRadio" style="margin:.1em 0 0 -.3em;display:flex">
                                                    &nbsp;
                                                    <label for="chkDenom">
                                                        <input type="radio" id="chkWindow" value="WINDOW" name="chkDeliveryType" /> Window
                                                    </label>&nbsp;&nbsp;&nbsp;
                                                    <label for="chkAmt">
                                                        <input type="radio" id="chkDoor" value="DOOR TO DOOR" name="chkDeliveryType" checked /> Door To Door
                                                    </label>
                                                </span>
                                            </div>
                                        </div>
                                    
                                         <div class="col-sm-6 form-group">
                                                <label for="CDPReason">Customer Ref NO.</label>
                                                <input type="text" id="txtDeliveryCustomerRef" class="form-control" placeholder="Customer Ref No." />
                                            </div>

                                            <div class="col-sm-6 form-group">
                                                <label for="CDPReason" id="lblDeliveryRoute">Route</label>
                                                <select id="ddlDeliveryRoute" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                    
                                           
                                         <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Shipment #</label>
                                                <input type="text" class="form-control" placeholder="Shipment #" id="txtDeliveryMOBNo">
                                            </div>
                                        </div>
                                    </div>
                                     <div class="col-sm-6">
                                        <div class="form-group disable" style="margin-top:.5em">
                                            <a class="button mobile" href="javascript:;" id="btnDeliverySaveData"><span><i class="fa  fa-database" style="margin-left: -.2em;"></i></span> Submit Delivery</a>
                                            <a class="button mobile disabledbtn" href="javascript:;" id="btnAddNewDelivery"><span><i class="fa  fa-database" style="margin-left: -.2em;"></i></span> Add New Delivery</a>                                        
                                        </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <div class="resultData" id="lblDeliveryResult">&nbsp;</div>
                                        </div>
                                </div>
                            </div>
                            
                            <div class="tab-pane fade" id="nav_Transfer" role="tabpanel" aria-labelledby="nav_Three">
                                <div class="row">
                                    <div class="row col-sm-6">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">From Branch <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlTransferFromBranch" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">To Branch <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlTransferToBranch" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Billing Customer <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlTransferBilling" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Customer <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlTransferCustomer" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="BillingCustomer">Commodity <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlTransferCommodity" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Sub Commodity <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlTransferSubCommodity" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row col-sm-6">                                   
                                            <div class="col-sm-6 form-group">
                                                <label for="CDPReason">Qty. <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <input type="text" id="txtTransferQTY" onkeypress="return isNumberDec(this,event)" class="form-control" placeholder="Qty." />
                                            </div>
                                             <div class="col-sm-6 form-group">
                                                <label for="CDPReason">Qty Type <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlTransferQtyType" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                           <div class="col-sm-6 form-group">
                                                <label for="CDPReason">Gross Weight <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <input type="text" id="txtTransferGrossWeight" class="form-control" onkeypress="return isNumberDec(this,event)" placeholder="Weight" />
                                            </div>
                                            <div class="col-sm-6 form-group">
                                                <label for="CDPReason">Unit <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlTransferUnit" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                    
                                            <div class="col-sm-6 form-group">
                                                <label for="CDPReason">Net Weight <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <input type="text" id="txtTransferNetWeight" class="form-control" onkeypress="return isNumberDec(this,event)" placeholder="Weight" />
                                            </div>
                                            <div class="col-sm-6 form-group">
                                                <label for="CDPReason">Unit <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <select id="ddlTransferNetUnit" name="select" class="form-control form-control-inverse disabledSwitch">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Transfer Date  (dd-mm-yyyy) <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                                <input type="text" class="datepicker form-control" placeholder="dd-mm-yyyy" id="txtTransferDate">
                                            </div>
                                        </div>
                                    
                                            <div class="col-sm-6 form-group">
                                                <label for="CDPReason">Route</label>
                                                <select id="ddlTransferRoute" name="select" class="form-control form-control-inverse">
                                                    <option value="">--Select--</option>
                                                </select>
                                            </div>
                                    
                                            <div class="col-sm-6 form-group">
                                                <label for="CDPReason">Customer Ref NO.</label>
                                                <input type="text" id="txtTransferCustomerRef" class="form-control" placeholder="Customer Ref No." />
                                            </div>
                                         <div class="col-sm-12">
                                            <div class="form-group">
                                                <label for="CDPReason">Shipment #</label>
                                                <input type="text" class="form-control" placeholder="Shipment #" id="txtTransferMOBNo">
                                            </div>
                                        </div>
                                    </div>
                                     <div class="col-sm-6">
                                        <div class="form-group disable">
                                            <label for="CDPReason">&nbsp;</label><br />
                                            <a class="button mobile" href="javascript:;" id="btnTransferSaveData"><span><i class="fa fa-send" style="margin-left: -.2em;"></i></span> Submit Transfer</a>
                                            <a class="button mobile disabledbtn" href="javascript:;" id="btnAddNewTransfer"><span><i class="fa fa-send" style="margin-left: -.2em;"></i></span> Add New Transfer</a>
                                        </div>
                                      </div>
                                      <div class="col-sm-6">
                                            <div class="resultData" id="lblTransferResult">&nbsp;</div>
                                      </div>
                                </div>
                            </div>
                        </div>
                     </section>
                </div>
            </div>
        </div>
        <div class="lg-modal md-modal md-effect-1" style="margin-top: 5%" id="modelCustomerData">
            <div class="box md-content">
                <div class="modelHeader">
                    <h5><span>Customer Data</span></h5>
                    <a class="close btnCloseCustomer"><i class="fa-close fa"></i></a>
                </div>
                <div class="box-body bgJob">
                    <h5>Customer</h5>
                    <div class="row">
                        <div class="col-sm-12 col-xl-3">
                            <div class="form-group">
                                <label>Customer Name</label>
                                <input type="text" id="txtCustomerName" class="form-control" placeholder="Customer Name" />
                            </div>
                        </div>
                        <div class="col-sm-12 col-xl-4">
                            <div class="form-group">
                                <label>Address</label>
                                <textarea id="txtCustomerAddress" class="form-control addNumLength" name="w3review" rows="1" placeholder="Customer Address" cols="40"></textarea>
                            </div>
                        </div>
                        <div class="col-sm-12 col-xl-2">
                            <div class="form-group">
                                <br />
                                <a class="button mobile submitCustomer" href="javascript:;" id="#" style="margin-left: -1em;"><span><i class="fa  fa-user" style="margin-right: .2em;"></i></span>Add</a>
                            </div>
                        </div>
                    </div>
                    <hr />
                    <h5>Sub Customer</h5>
                    <div class="row" style="margin-bottom: .5em;">
                        <div class="col-sm-12 col-xl-2">
                            <div class="form-group">
                                <label>Customer <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                <select id="ddCustomerAdd" name="select" class="form-control form-control-inverse">
                                    <option value="">--Select--</option>
                                </select>
                            </div>
                        </div>
                        <div class="col-sm-12 col-xl-2">
                            <div class="form-group">
                                <label>SubCustomer Name <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                <input type="text" id="txtSubCustomerName" class="form-control" placeholder="Sub Customer Name" />
                            </div>
                        </div>
                        <div class="col-sm-12 col-xl-2">
                            <div class="form-group">
                                <label for="CDPReason">State <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                <select id="ddlSubCustomerState" name="select" class="form-control form-control-inverse">
                                    <option value="">--Select--</option>
                                </select>
                            </div>
                        </div>
                        <div class="col-sm-12 col-xl-2">
                            <div class="form-group">
                                <label for="CDPReason">City <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                <select id="ddlSubCustomerCity" name="select" class="form-control form-control-inverse">
                                    <option value="">--Select--</option>
                                </select>
                            </div>
                        </div>
                        <div class="col-sm-12 col-xl-2">
                            <div class="form-group">
                                <label>PinCode <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                <input type="text" id="txtSubCustomerPincode" onkeypress="return isNumber(event)" class="form-control" placeholder="Pincode" />
                            </div>
                        </div>
                        <div class="col-sm-12 col-xl-2">
                            <div class="form-group">
                                <label>Contact Person</label>
                                <input type="text" id="txtSubCustomerPerosn" onkeypress="return isValidText(event)" class="form-control" placeholder="Contact Person" />
                            </div>
                        </div>
                        <div class="col-sm-12 col-xl-2">
                            <div class="form-group">
                                <label>Contact Number</label>
                                <input type="text" id="txtSubCustomerPhone" onkeypress="return isNumber(event)" class="form-control" placeholder="Contact Number" />
                            </div>
                        </div>
                        <div class="col-sm-12 col-xl-4">
                            <div class="form-group">
                                <label>Address <i style="color: red; font-size: .5em" class="fa fa-star"></i></label>
                                <textarea id="txtSubCustomerAdd" class="form-control addNumLength" onkeypress="return isValidAlphaNum(event)" name="w3review" rows="1" placeholder="Customer Address" cols="40"></textarea>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="form-group disable">
                                <br />
                               <%-- <a class="button mobile addSubCustomerData" href="javascript:;" id="#" style="margin-left: -1em;"><span><i class="fa  fa-user" style="margin-right: .2em;"></i></span>Add</a>&nbsp;&nbsp;&nbsp;--%>
                                <a class="button mobile submitSubCustomer" href="javascript:;" id="#" style="margin-left: -1em;"><span><i class="fa  fa-user" style="margin-right: .2em;"></i></span>Submit</a>&nbsp;&nbsp;&nbsp;
                                <a class="button mobile disabledbtn addSubCustomerDataReset" href="javascript:;" id="#" style="margin-left: 0;"><span><i class="fa  fa-recycle" style="margin-right: .2em;"></i></span>Reset</a>
                            </div>
                        </div>
                    </div>
                    <div class="tableAssignForm tableResponsive">
                        <table class="table table-bordered table-striped table-sticky tableBox">
                            <thead class="head">
                                <tr>
                                    <th class="hdndisplay1">customerID</th>
                                    <th>Customer Name</th>
                                    <th class="hdndisplay1">subcustomerid</th>
                                    <th>SubCustomer Name</th>
                                    <th>Address </th>
                                    <th class="hdndisplay1">stateID</th>
                                    <th>State </th>
                                    <th class="hdndisplay1">cityID</th>
                                    <th>City </th>
                                    <th>Pincode </th>
                                    <th>Contact Person </th>
                                    <th>Contact No.</th>
                                    <th></th>
                                </tr>
                            </thead>
                            <tbody id="tbodySubcustomerData">
                            </tbody>
                        </table>
                    </div>

                </div>
                
            </div>
        </div>
        
        <div class="md-modal md-effect-1" id="challanModal">
            <div class="box md-content">
                <div class="modelHeader">
                    <h5><span><b>View Challan Images</b> &nbsp;</span></h5>
                    <a class="close btnModelClose" id="closeCHmodal"><i class="fa-close fa"></i></a>
                </div>
                <div class="box-body row">
                    <div class="tableHeight tableResponsive" style="max-height: calc(100vh - 250px) !important;">
                        <table class="tblOtpData table table-bordered table-striped">
                            <thead>
                                <tr>
                                    <th>SrNo.</th>
                                    <th class="hdndisplay1">photoid</th>
                                    <th class="hdndisplay1">dailyruniacid</th>
                                    <th>job#</th>
                                    <th>capturedon</th>
                                    <th>phototype</th>
                                    <th>Photo</th>
                                </tr>
                            </thead>
                            <tbody id="tbodyChallamImage"></tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>

        <div class="sm-modal md-modal md-effect-1" id="modelImages">
            <div class="box md-content">
                <div class="modelHeader">
                    <h5><span><b>View Images</b> &nbsp;</span></h5>
                    <a class="close btnModelClose" id="closeModelImages"><i class="fa-close fa"></i></a>
                </div>
                <div class="box-body row">
                    <div class="col-sm-12 imgMiddle" id="challanImage">
                    </div>
                </div>
            </div>
        </div>
       
        <div class="md-overlay"></div>
        <input type="hidden" id="txtPagination" class="form-control" value="25"/>
        <input type="hidden" id="hdnJobTypeWMS" class="form-control" value="" />
        <input type="hidden" id="txtAddJobMode" class="form-control" value="Add" />
        <input type="hidden" id="txtUpdateJobMode" class="form-control" value="" />
        <input type="hidden" id="hdnisBGSTransferJobTabVisible" class="form-control" value="" />
        <input type="hidden" id="txtBGSJOBID" class="form-control" value="" />
        <input type="hidden" id="hdnSubcustomerid" class="form-control" value="" />
        <div class="StopLoaderGIF"></div>
        <%--<script type="text/javascript" src="js/bgsJob_final.js"></script>--%>
        <script type="text/javascript" src="js/bgsJob.js"></script>

        <script type="text/javascript">

            $('a#closeCHmodal').click(function () {
                $("#challanModal").removeClass("md-show");
            });
            $('a#closeModelImages').click(function () {
                $("#modelImages").removeClass("md-show");
                $("#challanModal").addClass("md-show");
            });

            $("a#UWflip1").click(function () {
                $("#panelSearch1").slideToggle("fast");
            });
            $("a#CloseSlideFlip").click(function () {
                $("#panelSearch1").slideToggle("fast");
            });
            function ShowLocalDate() {
                var dNow = new Date();
                //var localdate = dNow.getDate() + '-' + (dNow.getMonth() + 1) + '-' + dNow.getFullYear();
                var dd = dNow.getDate();
                var mm = dNow.getMonth() + 1;
                var yyyy = dNow.getFullYear();
                if (dd < 10) {
                    dd = '0' + dd;
                }
                if (mm < 10) {
                    mm = '0' + mm;
                }
                var today = dd + '-' + mm + '-' + yyyy;
                $('#txtDeliveryDate').val(today);
                $('#txtPickupDate').val(today);
                $('#txtJobFromDate').val(today);
                $('#txtToFromDate').val(today);
            }
            $(document).ready(function () {
                ShowLocalDate();
                var maxLength = 6;
                $('.numLength').on('keydown keyup change', function () {
                    var char = $(this).val();
                    var charLength = $(this).val().length;
                    if (charLength > maxLength) {
                        alert('Length is not valid, maximum ' + maxLength + ' allowed.');
                        $(this).val(char.substring(0, maxLength));
                    }
                });
                var addMaxLength = 500;
                $('.addNumLength').on('keydown keyup change', function () {
                    var char = $(this).val();
                    var charLength = $(this).val().length;
                    if (charLength > addMaxLength) {
                        alert('Length is not valid, maximum ' + addMaxLength + ' allowed.');
                        $(this).val(char.substring(0, addMaxLength));
                    }
                });
            });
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
            function isNumber(evt) {
                var txt = String.fromCharCode(evt.which);
                if (!txt.match("[0-9]")) {
                    return false;
                }
            }
            function isNumberDec(current, evt) {
                var txt = String.fromCharCode(evt.which);
                if (!txt.match("[0-9.]")) {
                    return false;
                }
                if (($(current).val().indexOf('.') != -1) && ($(current).val().substring($(current).val().indexOf('.'), $(current).val().indexOf('.').length).length > 2)) {
                    if (evt.keyCode !== 8 && evt.keyCode !== 46) {
                        evt.preventDefault();
                    }
                }
            }
            $('#txtPickupDate').on("change", function () {
                var pickupDate = $(this).val();
                var validate = isDate(pickupDate);
                if (validate == false) {
                    alert("Please Enter A valid Date");
                    $("#txtPickupDate").val('');
                }
                else {
                    bindRouteData();
                }
            });
            $('#txtDeliveryDate').on("change", function () {
                var DeliveryDate = $(this).val();
                var validate = isDate(DeliveryDate);
                if (validate == false) {
                    alert("Please Enter A valid Date");
                    $("#txtDeliveryDate").val('');
                }
                else {
                    bindDeliveryRoute();
                }
            });

            function isDate(value) {
                var re = /^(?=\d)(?:(?:31(?!.(?:0?[2469]|11))|(?:30|29)(?!.0?2)|29(?=.0?2.(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00)))(?:\x20|$))|(?:2[0-8]|1\d|0?[1-9]))([-.\/])(?:1[012]|0?[1-9])\1(?:1[6-9]|[2-9]\d)?\d\d(?:(?=\x20\d)\x20|$))?(((0?[1-9]|1[012])(:[0-5]\d){0,2}(\x20[AP]M))|([01]\d|2[0-3])(:[0-5]\d){1,2})?$/;
                var flag = re.test(value);
                return flag;
            }
            $('a#searchBGSJobData').click(function () {
                searchBGSJob_Data("search");
                $("#panelSearch1").slideToggle("fast");
            });
            $('a#searchWMSMigratedJOB').click(function () {
                searchWMSMigratedJOB_Data("WMS",'120');
            });
            $('a#searchWMSNotAssignRouteJOB').click(function () {
                searchWMSMigratedJOB_Data("Route",'115');
            });
            $('a#btnPickupSaveData').click(function () {
                var UpdateJobMode = $("#txtUpdateJobMode").val();
                if (UpdateJobMode == 'True') {
                    submitPickupDataUpdate();
                }
                else {
                    submitPickupData();
                }
            });
            $('a#btnAddNewPickup').click(function () {
                resetPickupData();
            });
            $('a#btnDeliverySaveData').click(function () {
                var UpdateJobMode = $("#txtUpdateJobMode").val();
                if (UpdateJobMode == 'True') {
                    submitDeliveryDataUpdate();
                }
                else {
                    submitDeliveryData();
                }
            });
            $('a#btnAddNewDelivery').click(function () {
                resetDeliveryData();
            });
            $('a.btnModelClose').click(function () {
                $("#ModelAddJob").removeClass("md-show");
                searchBGSJob_Data();
                $('#btnPickupSaveData').removeClass("disabledSwitch");
                $('#btnDeliverySaveData').removeClass("disabledSwitch");
            });
            $('a.AddJob').click(function () {
                $("#modelHeader").text("Add Job");
                $("#ModelAddJob").addClass("md-show");
                resetPickupData();
                resetDeliveryData();
                ResetModelData();

                $("#txtAddJobMode").val('');
                $("#txtUpdateJobMode").val('');
                $("#txtBGSJOBID").val('');
                $('#btnPickupSaveData').removeClass("disabledSwitch");
                $('#btnDeliverySaveData').removeClass("disabledSwitch");
            });

            $('a#btnAddNewTransfer').click(function () {
                resetTransferData();
            });

            $('a#btnTransferSaveData').click(function () {
                var UpdateJobMode = $("#txtUpdateJobMode").val();
                if (UpdateJobMode == 'True') {
                    submitTransferJOBDataUpdate();
                }
                else {
                    submitTransferJOBData();
                }
            });

            $('a.addPickupCustomer').click(function () {
                $("#modelCustomerData").removeClass("md-show");
                $("#ModelAddJob").removeClass("md-show");
                $("#modelCustomerData").addClass("md-show");
                bindBGSSubCustomerData("pickup");
                resetSubCustomerData();
            });

            $('a.addDeliveryCustomer').click(function () {
                $("#modelCustomerData").removeClass("md-show");
                $("#ModelAddJob").removeClass("md-show");
                $("#modelCustomerData").addClass("md-show");
                resetSubCustomerData();
                bindBGSSubCustomerData("delivery");
            });
            $('a.btnCloseCustomer').click(function () {
                $("#modelCustomerData").removeClass("md-show");
                $("#ModelAddJob").removeClass("md-show");
                $("#ModelAddJob").addClass("md-show");
                resetSubCustomerData();
            });

            $('a.submitCustomer').click(function () {
                submitCustomerData();
                resetSubCustomerData();
            });

            $('a.addSubCustomerDataReset').click(function () {
                resetSubCustomerData();
            });
            $('a.submitSubCustomer').click(function () {
                var subcustomerid = $("#hdnSubcustomerid").val();
                var action = "";
                if (subcustomerid === "" || subcustomerid === null) {
                    action = "INSERT";
                }
                else {
                    action = "UPDATE";
                }
                submitSubCustomer(action);
            });
        </script>

    </form>
</body>
</html>
<%--https://www.encodedna.com/2013/02/multiple-file-upload-in-aspdotnet.htm--%>