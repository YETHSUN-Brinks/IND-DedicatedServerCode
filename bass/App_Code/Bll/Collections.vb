'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/06/2005
'Modified By    : VishalSingh
'Modified On    : 10/10/2005
'Path           :
'Version        : 1.0
'Description    :
'*******************************************************************
Imports System
Imports System.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer.Collections
    Public Class AtmAccessGrpColloection
        Inherits ArrayList
        Public Enum AtmAccessGrp
            accessoriesgrpid
            grpname
            description
            remarks
        End Enum
    End Class

    Public Class DRAtmLockNotOpenColloection
        Inherits ArrayList
        Public Enum DRAtmNotOpen
            locknotopenid
            atmid
            atmnumber
            routeid
            routeno
            fromdate
            todate
            branchid
            branchname
            remarks
            customerid
            customername
        End Enum
    End Class

    Public Class InterfaceCollections
        Inherits ArrayList
        Public Enum PrgInterface
            servicelockid
            interfaceid
            interfacename
            servicetypeid
            servicetype
            remarks
        End Enum
    End Class
    Public Class ServiceLockCollections
        Inherits ArrayList
        Public Enum ServiceLock
            servicelockid
            interfaceid
            interfacename
            servicetypeid
            servicetype
            remarks
        End Enum
    End Class
    Public Class AtmDtlAccessoriesCollection
        Inherits ArrayList
        Public Enum AtmDtlAccessories
            atmdtlAssid
            atmid
            accessoriesid
            name
            description
            remarks
            atmnumber
            branchid
            branchname
        End Enum
    End Class
    Public Class StopDtlAccessoriesColloection
        Inherits ArrayList
        Public Enum StopDtlAccessories
            stopdtlAssid
            stopid
            accessoriesid
            accessoriesgrpid
            name
            description
            remarks
            branchid
            branchname
            stopname
            stopdesc
        End Enum
    End Class
    Public Class AtmAccessoriesColloection
        Inherits ArrayList
        Public Enum AtmAccessories
            accessoriesid
            name
            description
            remarks
            accessoriesgrpid
            grpname
        End Enum
    End Class
    Public Class LockTypeColloection
        Inherits ArrayList
        Public Enum locktype
            locktypeid
            locktypecode
            locktypename
            remarks
            addedby
        End Enum
    End Class
    Public Class DailyRunStopColloection
        Inherits ArrayList
        Public Enum dailyrunstop
            dailyrunid
            stopid
            arrivaltime
            servicetypeid
            servicegroup
            dailyrunstopid
            stopname
            statusid
            amount
            remarks
            updated
        End Enum
    End Class

    Public Class MasterRunStopColloection
        Inherits ArrayList
        Public Enum MasterRunStop
            masterruncitid
            masterrunid
            stopid
            routeid
            distencekm
            stopname
            locationaddres
            cityid
            cityname
            landmarkid
            landmarkname
            pincode
            phone
            mobile
            arrivaltime
            servicetypeid
            remarks
            updated
            servicetype
            servicesubgroupid
            servicegroupid
            servicesubgroup
            customerid
            stopdesc
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class BillToCustDtColloection
        Inherits ArrayList
        Public Enum BillToCustDt
            btcdtlid
            billtocustomerid
            servicecustomerid
            BillToCustomer
            ServiceCustomer
            customerid
            customername
            customercode
            statusid
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class LobColloection
        Inherits ArrayList
        Public Enum Lob
            lobid
            lob
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class RouteSheetATMColloection
        Inherits ArrayList
        Public Enum DailyRun
            routesheetid
            dailyrunatmid
            km
            arrivaltime
            departuretime
            closeseal
            auditcount
            overagee
            shortage
            atmid
            atmnumber
            statusid
            rundate
            dailyrunid
            atmofficer1name
            upperlockid
            lowerlockid
            statusname
            rsp1
            rsp2
            billtocustomer
            isamtrequired
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class DailyRunColloection
        Inherits ArrayList
        Public Enum DailyRun
            locktypecode
            dailyrunid
            branchid
            atmids
            auditcount
            closeseal
            rundate
            dayno
            runno
            runamt
            shiftid
            starttime
            endtime
            vehicleid
            atmofficer1empid
            atmofficer2empid
            remarks
            isfinalised
            iscompleted
            branchcode
            branchname
            timezoneid
            timezone
            shiftname
            employeecode
            fname
            lname
            mname
            atmoff2code
            atmoff2fname
            atmoff2lname
            atmoff2mname
            vehicleno
            routeid
            routeno
            driver
            dfname
            dlname
            dmname
            gunman1
            g1fname
            g1lname
            g1mname
            gunman2
            g2fname
            g2lname
            g2mname
            runtypeid
            branchescalationid
            stoptime
            ismhlock1
            issnglock1
            manual1
            ismhlock2
            issnglock2
            manual2
            kmin
            kmout
            loader1id
            loader1name
            loader2name
            loader2id
            rsp1
            openinterfaceid
            closeinterfaceid
            isclose
            flmcallid
            cellnumber1
            cellnumber2
            locktypeid
            isHistoricalrun
            reasonid
            atmofficer1_branch
            atmofficer2_branch
            driver_branch
            gunman1_branch
            gunman2_branch
            loader1_branch
            loader2_branch
            vehicle_branch
            ismhlock
            issnglock
            manual
            dailyrunidlock
            regno
            isroutestarted
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class BranchHolidayColloection
        Inherits ArrayList
        Public Enum BranchHoliday
            branchholidayid
            branchid
            branchname
            holidayid
            holiday
            hdate
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class HolidayColloection
        Inherits ArrayList
        Public Enum Holiday
            holidayid
            holiday
            hdate
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class BranchShiftColloection
        Inherits ArrayList
        Public Enum BranchShift
            branchshiftid
            branchid
            branchname
            shiftid
            shiftno
            shiftname
            starttime
            endtime
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class DailyRunAtmForLockCloseColloection
        Inherits ArrayList
        Public Enum DailyRunAtmForClose
            dailyrunatmlockid
            dailyrunatmid
            dailyrunid
            atmid
            pin1
            pin2
            pin3
            pin4
            ocombo
            ecombo
            statusid
            islockclose
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class DailyRunAtmForLockColloectionC
        Inherits ArrayList
        Public Enum DailyRunAtmForLock
            dailyrunatmid
            dailyrunid
            atmid
            arrivaltime
            servicetypeid
            atmamount
            remarks
            branchid
            rundate
            dayno
            runno
            runamt
            shiftid
            starttime
            endtime
            isfinalised
            atmnumber
            landmarkname
            customername
            lowerlocktypeid
            lowerlocktypecode
            lowerlockserial
            upperlocktypeid
            upperlocktypecode
            upperlockserial
            atmofficer1empid
            rsp1
            rsp2
            snglockno
            ocombo
            oprresult
            tkid
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class DailyRunAtmForLockColloection
        Inherits ArrayList
        Public Enum DailyRunAtmForLock
            dailyrunatmid
            dailyrunid
            atmid
            arrivaltime
            servicetypeid
            atmamount
            remarks
            branchid
            rundate
            dayno
            runno
            runamt
            shiftid
            starttime
            endtime
            isfinalised
            atmnumber
            landmarkname
            customername
            lowerlocktypeid
            lowerlocktypecode
            lowerlockserial
            upperlocktypeid
            upperlocktypecode
            upperlockserial
            atmofficer1empid
            rsp1
            rsp2
            snglockno
            tkid

            newatmofficerid
            oldatmofficerid
            atmislockclose
            comboislockclose
            newatmofficer
            oldatmofficer
            routeid
        End Enum 'HoldCode
    End Class 'HoldCodeCollection

    Public Class AtmForMasterRunColloection
        Inherits ArrayList
        Public Enum AtmForMasterRun
            branchid
            atmid
            atmnumber
            routeid
            landmarkname
            distkmfrombranch
            upperlockid
            upperlock
            lowerlockid
            lowerlock
            customerid
            atmaddress
            locationid
            locationname
            landmarkid
            routeno
            serviceid
            servicetype
            customername
            'HatchType
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class MasterRunColloection
        Inherits ArrayList
        Public Enum MasterRun
            masterrunid
            branchid
            branchname
            timezoneid
            timezone
            dayno
            runno
            shiftid
            shiftname
            starttime
            endtime
            branchescalationid
            escalationno
            vehicleid
            vehicleno
            atmofficer1empid
            atmofficer1empname
            atmofficer2empid
            atmofficer2empname
            remarks
            routeid
            ismhlock1
            issnglock1
            manual1
            ismhlock2
            issnglock2
            manual2
            atmstopcount
            atmofficer1_branch
            atmofficer2_branch
            vehicle_branch
            runtypeid
            HatchType
            isdcvroute
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class AtmRejectedColloection
        Inherits ArrayList
        Public Enum AtmRejected
            atmrejectedid
            atmdetailid
            atmid
            statusid
            statusname
            rejectedreasonid
            rejectedreason
            remarks
            atmnumber
            cashbranchid
            branchname
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class RejectedReasonCollection
        Inherits ArrayList
        Public Enum RejectedReason
            rejectedreasonid
            parentid
            rejectedreason
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class AtmCountStatusCollection
        Inherits ArrayList
        Public Enum AtmCountStatus
            paramid
            code
            param
            status
            pvalue
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class BranchRouteCollection
        Inherits ArrayList
        Public Enum BranchRoute
            branchrouteid
            branchid
            branchcode
            branchname
            routeid
            routeno
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class RouteCollection
        Inherits ArrayList
        Public Enum Route
            routeid
            routeno
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class BranchEmpCellCollection
        Inherits ArrayList
        Public Enum BranchEmpcell
            empcellid
            employeeid
            employeecode
            fname
            mname
            lname
            fullname
            branchcode
            branchname
            cellularid
            cellnumber
            cellulardescription
            allotedon
            revokedon
            remarks
            branchid
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class BiilToCustomerCollection
        Inherits ArrayList
        Public Enum BiilToCustomer
            billtocustomerid
            billtocustomer
            address
            cityid
            citycode
            cityname
            stateid
            statecode
            statename
            countrycode
            countryname
            pincode
            phone
            mobile
            fax
            email
            remarks
        End Enum
    End Class
    Public Class StopsCollection
        Inherits ArrayList
        Public Enum Stops
            stopid
            stoptypeid
            branchid
            branchcode
            branchname
            customerid
            billtocustomer
            billtocustomerid
            address
            distencekm
            locationaddres
            landmarkid
            landmarkname
            locationname
            locationid
            cityid
            citycode
            cityname
            srvicetypeid
            servicetype
            servicesubgroupid
            servicesubgroup
            servicegroupid
            servicegroup
            lobid
            lob
            pincode
            phone
            mobile
            remarks
            arrivaltime 'manish modified
            'landmark
            stateid
            statecode
            statename
            masterruncitid 'manish modified 
            'countryid
            'countrycode
            'countryname
            'zoneid
            'zonename
            stopdesc
            customerunid
            takeoverdate
            accountno
            hierarchycode
            ''' New Change End as on 13-02-2009 for Atm Site Name
            atmsiteid
            atmsite
            ''' New Change End as on 13-02-2009 for Atm Site Name
            approvedby
            approvedon
            reasonid
            rejectedreason
            handoverdate
            stopdetail_statusid
            TOreasonid
            TOreason
            TOdate
            TOaddedby
            TOaddedon
            TOapprovedby
            TOapprovedon
            TOrejectedid
            TOrejectreason
            TOrejectedby
            TOrejectedon
            HOreasonid
            HOreason
            HOdate
            HOaddedby
            HOaddedon
            HOapprovedby
            HOapprovedon
            HOrejectedid
            HOrejectreason
            HOrejectedby
            HOrejectedon
            modifiedby
            modifiedon
            isdeleted
            stopdetailid
            dealercode
            billstopid
            additionalinfo1
            additionalinfo2
            additionalinfo3
            additionalinfo4
            additionalinfo5
            depdivisioncode
            cashLimit
            Merging
            domesticAWB
            pieces
            unitid
            shipmenttypeid
            dailyrunstopid
            dailyrunid
            departuretime
            departuredt
            arrivaldt
            parcelval
            qty
            servicetypeid
            km
            liabilityamt
            comodity
            comodityid
            shipmenttype
            Unit
            pickupstopname
            pickupdailyrunstopid
            atmofficer1name
            CustomerTypeId
            filename
            filepath
            isOTPSMSMandatory
            isCountingVerificationMandatory
            QRCodeType
            MBCroleid
            isMBCBudelCountRequired
            commoditytype
        End Enum
    End Class
    Public Class ServiceSubGroupCollection
        Inherits ArrayList
        Public Enum ServiceSubGroup
            servicesubgroupid
            servicegroup
            servicegroupid
            servicesubgroup
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class ServiceGroupCollection
        Inherits ArrayList
        Public Enum ServiceGroup
            servicegroupid
            servicegroup
            remarks
            lobid
            lob
        End Enum 'HoldCode
    End Class 'HoldCodeCollection

    Public Class NetworkSolutioncodeCollection
        Inherits ArrayList
        Public Enum Problemcode
            networksolutionid
            networkid
            networkname
            solutioncode
            solution
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection

    Public Class NetworkProblemcodeCollection
        Inherits ArrayList
        Public Enum Problemcode
            netowrkproblemcodeid
            networkid
            networkname
            problemcode
            problem
            remarks
            callgroupid
            callgroup
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class CustomerProblemcodeCollection
        Inherits ArrayList
        Public Enum CustomerCode
            customerproblemid
            customerid
            customername
            problemcode
            problem
            remarks
        End Enum 'Customercode
    End Class 'CustomerProblemcodeCollection
    Public Class CustomerSolutioncodeCollection
        Inherits ArrayList
        Public Enum SolutionCode
            customersolutionid
            customerid
            customername
            solutioncode
            solution
            remarks
        End Enum 'SolutionCode
    End Class 'CustomerSolutioncodeCollection
    Public Class BACustomerSolutionCodeCollection
        Inherits ArrayList
        Public Enum BACustSolutionCode
            bacustomersolutionid
            customerid
            customername
            customersolution
            basolution
        End Enum
    End Class
    Public Class BASwtProblemCodeCollection
        Inherits ArrayList
        Public Enum BASwtProblemCode
            banetworkproblemid
            networkid
            networkname
            networkproblemid
            networkproblemcode
            networkproblem
            baproblemid
            baproblemcode
            baproblem
            remarks
        End Enum
    End Class
    Public Class BASwtSolutionCodeCollection
        Inherits ArrayList
        Public Enum BASwtSolutionCode
            banetworksolutionid
            networkid
            networkname
            networksolution
            basolution
        End Enum
    End Class
    Public Class BACustomerProblemCodeCollection
        Inherits ArrayList
        Public Enum BACustProblemCode
            bacustomerproblemid
            customerid
            customername
            customerproblemid
            baproblemid
        End Enum
    End Class
    Public Class dsgnCollection
        Inherits ArrayList
        Public Enum dsgn
            employeetypeid
            parentid
            employeetype
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection

    Public Class shiftCollection
        Inherits ArrayList
        Public Enum shift
            shiftid
            branchid
            Shiftname
            branchname
            starttime
            endtime
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class EmpDetailcollection
        Inherits ArrayList
        Public Enum EmpDtl
            employeeid
            employeetypeid
            employeetype
            branchid
            branchcode
            branchname
            employeecode
            fname
            mname
            lname
            statusid
            statusname
            personalno
            nickname
            ismhlock
            rsp1
            rsp2
            issnglock
            snglockno
            manual
            manuallockno
            question
            answer
            remarks
            isbackupkey
            tkid
            tkidmh
        End Enum
    End Class

    Public Class SwitchContactCollection
        Inherits ArrayList
        Public Enum SwitchContact
            networkcontactid
            networkid
            contactperson
            mobile
            telephone
            email
            address1
            cityid
            pincode
            remarks
            cityname
            networkname
            statename
            zonename
            countryname
            countryid
            stateid
            fax
            zoneid
        End Enum 'HoldCode
    End Class
    Public Class AtmTransferCollection
        Inherits ArrayList
        Public Enum AtmTransfer
            atmtransferid
            frombranchid
            frombranchname
            tobranchid
            tobranchname
            oldatmid
            oldatmcode
            newatmid
            newatmcode
            transferdate
            remarks
            reason
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class atmsiteCollection
        Inherits ArrayList
        Public Enum atmsite
            atmsiteid
            atmsitecode
            atmsite
            remarks
            isdeleted
            landmarkid
            landmarkname
            locationid
            locationname
            branchid
            branchname
        End Enum
    End Class
    Public Class CustomerCollection
        Inherits ArrayList
        Public Enum Customer
            customerid
            customercode
            customername
            customeraddress
            cityid
            cityname
            pincode
            countryid
            countryname
            telephone
            faxnumber
            emailid
            branchid
            branchname
            salesrepresentative
            statusid
            statusname
            billcycle
            corp
            notifypager
            miscellaneous1
            miscellaneous2
            verifybrinkscrew
            namesfromalarmco
            added
            changed
            invoiceid
            lastinvoice
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class EscalationGroupCollection
        Inherits ArrayList
        Public Enum EscalationGroup
            escalationgroupid
            escalationid
            levelno
            employeeid2
            employeeid3
            employeeid4
            remarks
            escalationno
            branchcode
            branchname
            employeeid1
            emp2
            emp1
            emp3
            emp4
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class DispatchGroupCollection
        Inherits ArrayList
        Public Enum DispatchGroup
            dispatchgroupid
            dispatchgroupname
            remarks
            isdeleted
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class AuthorityCollection
        Inherits ArrayList
        Public Enum Authority
            authorityid
            authoritycode
            authority
            remarks
        End Enum
    End Class
    'Public Class VehicleCollection
    '    Inherits ArrayList
    '    Public Enum Vehicle
    '        branchvehicleid
    '        branchid
    '        branchname
    '        vehicleid
    '        remarks
    '        vehicletypeid
    '        vehicletype
    '    End Enum 'HoldCode
    'End Class 'HoldCodeCollection
    Public Class NetworkCollection
        Inherits ArrayList
        Public Enum network
            clsid
            networkid
            networkcode
            networkname
            address
            countryid
            countryname
            zoneid
            zonename
            stateid
            statename
            cityid
            cityname
            pincode
            telephone
            faxno
            emailid
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class AtmManufacturerCollection
        Inherits ArrayList
        Public Enum AtmManufacturer
            atmManufacturerid
            atmManufacturercode
            atmManufacturer
            address
            countryid
            countryname
            zoneid
            zonename
            stateid
            statename
            cityid
            cityname
            pincode
            telephone
            faxno
            emailid
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection

    Public Class DeviceCollection
        Inherits ArrayList
        Public Enum Device
            deviceid
            device
            networkaddress
            remarks
            isdeleted
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class responseareaCollection
        Inherits ArrayList
        Public Enum responsearea
            responsezoneid
            customerid
            customername
            responsezone
            responsetime1
            responsetime2
            responsetime3
            baiplresptime1
            baiplresptime2
            baiplresptime3
            remarks
            isdeleted
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class CustResponseZoneCollection
        Inherits ArrayList
        Public Enum CustResponseZone
            responsezoneid
            customerid
            customername
            responsezone
            responsetime1
            responsetime2
            responsetime3
            baiplresptime1
            baiplresptime2
            baiplresptime3
            remarks
            isdeleted
        End Enum 'HoldCode
    End Class 'HoldCodeCollection

    Public Class CityCollection
        Inherits ArrayList
        Public Enum City
            cityId
            StateID
            Cityname
            citycode
            statename
            Remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class NetworkErrorCollection
        Inherits ArrayList
        Public Enum NetworkError
            networkerrorid
            networkid
            networkname
            networkerror
            remarks
            isdeleted
            problem
            unitdown
        End Enum 'HoldCode
        Public Class networkempCollection
            Inherits ArrayList
            Public Enum networkemp
                networkempid
                networkid
                networkname
                networkempname
                telephone
                cellnumber
                emailid
                statusid
                statusname
                remarks
            End Enum 'HoldCode
        End Class 'HoldCodeCollection
        Public Class techcompempCollection
            Inherits ArrayList
            Public Enum techcompemp
                techcompempid
                techcompanyid
                techcompanyname
                techcompempname
                isverbalok
                statusid
                statusname
                isdeleted
                remarks
            End Enum 'HoldCode
        End Class 'HoldCodeCollection
        Public Class servicetypecollection
            Inherits ArrayList
            Public Enum servicetype
                servicetypeid
                servicetype
                remarks
                isdeleted
                [operator]
            End Enum 'HoldCode
        End Class 'HoldCodeCollection
        Public Class NetworkCollection
            Inherits ArrayList
            Public Enum Network
                networkid
                networkname
                telepone
                cellnumber
                remarks
            End Enum 'HoldCode
        End Class 'HoldCodeCollection
        Public Class DeviceTypeCollection
            Inherits ArrayList
            Public Enum DeviceType
                devicetypeid
                devicename
                remarks
            End Enum 'HoldCode
        End Class 'HoldCodeCollection
        Public Class CustomerCollection
            Inherits ArrayList
            Public Enum Customer
                customerid
                customercode
                customername
                customeraddress
                cityid
                pincode
                telephone
                fax
                email
                statusid
                networkid
                networkname
                cityname
                statusname
                stateid
                statename
                zoneid
                zonename
                countryid
                countryname
                remarks
            End Enum 'HoldCode
        End Class 'HoldCodeCollection
        Public Class AuthorityCollection
            Inherits ArrayList
            Public Enum Authority
                authorityid
                authoritycode
                authority
                remarks
            End Enum
        End Class
        Public Class CellularCollection
            Inherits ArrayList
            Public Enum Cellular
                cellularId
                branchid
                branchname
                cellnumber
                cellulardescription
                address
                remarks
            End Enum
        End Class
        Public Class AtmCollection
            Inherits ArrayList
            Public Enum Atm
                atmid
                atmnumber
                atmdscr
                statusid
                statusname
                customerid
                customername
                atmaddress
                cityid
                cityname
                stateid
                statename
                pincode
                telephone
                flmbranchid
                flmbranch
                responseareaid
                responsearea
                cashbranchid
                cashbranch
                atmmodelid
                atmmodel
                technicalcompanyid
                techcompanyname
                alarmcompanyid
                alarmcompanyname
                system
                alarm
                keypad
                mhlocknumber
                snglocknumber
                authorityid
                authority
                securityid
                security
                serviceid
                servicetype
                networkid
                networkname
                timezoneid
                timezone
                costctr
                alert_monitored_cell
                within_days
                remarks
                stoptypeid
                namesfromnetwork

            End Enum
        End Class
    End Class 'HoldCodeCollection


    Public Class techcompanycollection
        Inherits ArrayList
        Public Enum techcompany
            techcompanyid
            techcompanyname
            telephone
            isdeleted
            remark
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class solutioncodeCollection
        Inherits ArrayList
        Public Enum solutioncode
            solutioncodeid
            solutioncode
            callclassid
            callclass
            solution
            callgroupid
            callgroup
            iscorrected
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class problemcodeCollection
        Inherits ArrayList
        Public Enum Problemcode
            problemcodeid
            callclassid
            callclass
            problemcode
            problem
            remarks
            callgroupid
            callgroup
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class escalationCollection
        Inherits ArrayList
        Public Enum escalation
            escalationId
            branchID
            escalationno
            Remarks
            branchcode
            branchname

        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class employeetypeCollection
        Inherits ArrayList
        Public Enum employeetype
            employeetypeId
            employeetype
            Remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class StatusCollection
        Inherits ArrayList
        Public Enum Status
            StatusId
            ParentID
            Statusname
            Remarks
            statusparent
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class UnitCollection
        Inherits ArrayList
        Public Enum Unit
            unitid
            Unit
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class ShipmenttypeCollection
        Inherits ArrayList
        Public Enum Shipmenttype
            Shipmenttypeid
            Shipmenttype
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class branchemployeesCollection
        Inherits ArrayList
        Public Enum branchemployees
            isMISrole
            isOthersrole
            isSorterrole
            employeeid
            employeetypeid
            branchid
            employeecode
            fname
            lname
            statusid
            remarks
            employeetype
            branchcode
            branchname
            statusname
            personalno
            mname
            isapproved
            isrejected
            isrejectedid
            rejectedreason
            firstname
            parentid
            isatmorole
            isgunmanrole
            isdriverrole
            isloaderrole
            empname
            EmployeeRollType
            IsVaultOfficer
            IsCashier
        End Enum 'Employee
    End Class
    Public Class timezoneCollection
        Inherits ArrayList
        Public Enum timezone
            timezoneid
            timezone
            Remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class comboaaccessCollection
        Inherits ArrayList
        Public Enum comboaaccess
            comboid
            combo
            Remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class countryCollection
        Inherits ArrayList
        Public Enum country
            countryId
            countrycode
            countryName
            remarks
        End Enum
    End Class
    Public Class bankCollection
        Inherits ArrayList
        Public Enum bank
            bankId
            bankcode
            bankName
            'remarks
        End Enum
    End Class
    Public Class stateCollection
        Inherits ArrayList
        Public Enum state
            stateId
            countryid
            countryName
            zoneid
            zonename
            remarks
        End Enum
    End Class

    Public Class UPSMakeCollection
        Inherits ArrayList
        Public Enum UPSMake
            upsmakeid
            upsmakename
           
        End Enum
    End Class
    Public Class DefGroupPageCollection
        Inherits ArrayList
        Public Enum DefGroupPage
            GroupId
            PageId
            PageName
            Pagedesc
            AccessId
        End Enum
    End Class
    Public Class UserGroupCollection
        Inherits ArrayList
        Public Enum UserGroup
            GroupId
            Name
            Description
        End Enum 'UserGroup
    End Class 'UserGroupCollection
    Public Class GroupCollection
        Inherits ArrayList
        Public Enum Group
            groupid
            groupname
        End Enum
    End Class
    Public Class GroupPageCollection
        Inherits ArrayList
        Public Enum GroupPage
            GroupId
            GroupName
            PageId
            PageName
            AccessId
            AccessName
        End Enum 'GroupPage
    End Class 'GroupPageCollection
    Public Class UserMultipleLoginCollection
        Inherits ArrayList
        Public Enum UserMultipleLogin
            userid
            username
            ismultipleloginallowed
        End Enum
    End Class
    Public Class UserBranchCollection
        Inherits ArrayList
        Public Enum User
            userid
            username
            usertypeid
            usertype
        End Enum
    End Class
    Public Class BranchCollection
        Inherits ArrayList
        Public Enum Branch
            agencyid
            BranchID
            branchcode
            BranchName
            cityid
            cityname
            remarks
        End Enum 'Branch
    End Class 'BranchCollection
    Public Class UserCollection
        Inherits ArrayList
        Public Enum User
            userid
            username
            usertypeid
            usertype
            branchname
            branchid
            password
            GroupId
            GroupName
            [Operator]
            LogIn
            LogOut
            ActivityType
            Count
            Moves
            empid
            fname
        End Enum 'User
    End Class 'UserCollection
    Public Class alarmcompanycollection
        Inherits ArrayList
        Public Enum alarmcompany
            alarmcompanyid
            alarmcompanyname
            isdeleted
            remark
        End Enum 'HoldCode
    End Class
    Public Class AlarmCompEmpCollection
        Inherits ArrayList
        Public Enum AlarmCompEmp
            alarmcompanyempid
            alarmcompanyid
            alarmcompanyname
            alarmcompanyemp
            remarks
            isdeleted
            alarmcompanyempcode
            password
            statusid
            statusname
        End Enum
    End Class
    Public Class SecurityCollection
        Inherits ArrayList
        Public Enum Security
            securityid
            securitycode
            security
            remarks
            isdeleted
        End Enum
    End Class
    Public Class networkempCollection
        Inherits ArrayList
        Public Enum networkemp
            networkempid
            networkid
            networkname
            networkempname
            isverbalok
            statusid
            statusname
            remarks
            isdeleted
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class techcompempCollection
        Inherits ArrayList
        Public Enum techcompemp
            techcompempid
            techcompanyid
            techcompanyname
            techcompempname
            isverbalok
            statusid
            statusname
            isdeleted
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection

    Public Class servicetypecollection
        Inherits ArrayList
        Public Enum servicetype
            servicetypeid
            servicetype
            servicesubgroupid
            servicesubgroup
            servicegroupid
            servicegroup
            remarks
            isdeleted
            [operator]
            activityname
            activityid
            servicetime
            isamtrequired
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class PageCollection
        Inherits ArrayList
        Public Enum Page
            pageid
            pagedesc
            pagename
            pageurl
        End Enum 'Page
    End Class 'PageCollection
    Public Class CellularCollection
        Inherits ArrayList
        Public Enum Cellular
            cellularId
            branchid
            branchname
            cellnumber
            cellulardescription
            address
            remarks
        End Enum
    End Class
    Public Class DeviceTypeCollection
        Inherits ArrayList
        Public Enum DeviceType
            devicetypeid
            devicename
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class AtmRestricationTimeCollection
        Inherits ArrayList
        Public Enum Atm
            atmid
            atmnumber
            open24x7
            AvailableFrom
            AvailableTo
            rejectedreasonid
            AMPMFrom
            AMPMTo
        End Enum
    End Class
    Public Class AtmCollection
        Inherits ArrayList
        Public Enum Atm
            atmid
            atmnumber
            atmdscr
            statusid
            statusname
            customerid
            customername
            atmaddress
            cityid
            cityname
            stateid
            statename
            pincode
            telephone
            flmbranchid
            flmbranch
            responseareaid
            responsearea
            cashbranchid
            cashbranch
            atmmodelid
            atmmodel
            technicalcompanyid
            techcompanyname
            alarmcompanyid
            alarmcompanyname
            system
            alarm
            keypad
            mhlocknumber
            snglocknumber
            authorityid
            authority
            securityid
            security
            serviceid
            servicetype
            networkid
            networkname
            timezoneid
            timezone
            costctr
            alert_monitored_cell
            within_days
            remarks
            namesfromnetwork
            locationid
            locationname
            landmarkid
            landmarkname
            citycode
            parentid
            faxno
            flmbrachcode
            flmbranchname
            branchid
            cashbranchcode
            cashbranchname
            routeid
            routeno
            responsezoneid
            responsezone
            responsetime1
            responsetime2
            responsetime3
            baiplresptime1
            baiplresptime3
            baiplresptime2
            distkmfrombranch
            nearestatmid
            nearestatmiddistkm
            atmmodelseriesid
            atmseries
            atmmachinetypeid
            atmmachinetype
            networkcode
            atmmanufacturerid
            atmmanufacturercode
            atmmanufacturer
            techcompanyid
            techcompanycode
            machinesrno
            atmsiteid
            atmsitecode
            atmsite
            takeoverdate
            effectivedate
            customercode
            statecode
            zoneid
            zonename
            countryname
            countrycode
            countryid
            isdeleted
            reasonid
            reason
            customerids
            ServiceCustomer
            billtocustomerid
            billtocustomer
            custatmnumber
            onoffsite
            FeederBranchId
            AvailableFrom
            AvailableTo
            AccessReasonId
            IsOpen
            IsRuleEnable
            TATRemarks
        End Enum
    End Class
    Public Class AtmLWCollection
        Inherits ArrayList
        Public Enum Atm
            atmid
            customerid
            customername
            cashbranchname
            atmnumber
            cashbranchid
            flmbranchid
            flmbranchname
            atmsite
            statusid
            statusname
        End Enum
    End Class
    Public Class AtmOnHoldCollection
        Inherits ArrayList
        Public Enum AtmOnHold
            atmdetailid
            atmid
            atmnumber
            atmdscr
            statusid
            statusname
            onholddate
            remarks
            customerid
            customername
            flmbranchid
            branchname
            isapproved
            approvedbyid
            approvedbyname
            approveon

        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class AtmOnResumeCollection
        Inherits ArrayList
        Public Enum AtmOnHold
            atmdetailid
            atmid
            atmnumber
            atmdscr
            statusid
            statusname
            onresumedate
            remarks
            customerid
            customername
            flmbranchid
            branchname
            isapproved
            approvedbyid
            approvedbyname
            approveon

        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class AtmModelCollection
        Inherits ArrayList
        Public Enum AtmModel
            atmmodelcode
            atmmodel
            atmmanufacturer
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class AtmTakenOverCollection
        Inherits ArrayList
        Public Enum AtmTakenOver
            atmdetailid
            atmid
            atmnumber
            customerid
            customername
            branchid
            branchname
            takenoverdate
            remarks
            reasonid
            reason
            isapproved
            approvedbyid
            approvedbyname
            approveon
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class AtmHandedOverCollection
        Inherits ArrayList
        Public Enum AtmHandedOver
            atmdetailid
            atmid
            atmnumber
            customerid
            customername
            branchid
            branchname
            handedoverdate
            remarks
            reasonid
            reason
            isapproved
            approvedbyid
            approvedbyname
            approveon
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class AtmReasonCollection
        Inherits ArrayList
        Public Enum AtmReason
            reasonid
            reason
            branchid
            branchname
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class AtmLocationCollection
        Inherits ArrayList
        Public Enum AtmLocation
            locationid
            locationname
            branchid
            branchname
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class AtmLandmarkCollection
        Inherits ArrayList
        Public Enum AtmLandmark
            landmarkid
            landmarkname
            branchid
            branchname
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class AtmEntranceCollection
        Inherits ArrayList
        Public Enum AtmEntrance
            atmEntranceid
            atmEntrance
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class ZoneCollection
        Inherits ArrayList
        Public Enum Zone
            zoneid
            zonename
            countryid
            countryname
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class CallClassCollection
        Inherits ArrayList
        Public Enum CallClass
            callClassid
            callClass
            callGroupid
            callGroup
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class CallGroupCollection
        Inherits ArrayList
        Public Enum CallGroup
            CallGroupid
            CallGroup
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class BranchPinCollection
        Inherits ArrayList
        Public Enum BranchPin
            branchpinid
            branchid
            branchname
            combopin
            remarks
        End Enum
    End Class
    Public Class EmployeePinCollection
        Inherits ArrayList
        Public Enum EmployeePin
            manualpin
            mhpin
            sngpin
            pinid
            employeeid
            fname
            branchid
            branchcname
            lockid
            pin1
            pin2
            pin3
            pin4
            keypad
            remarks
            locktypename
            pin5
        End Enum 'HoldCode
    End Class
    Public Class BranchCustomerCollection
        Inherits ArrayList
        Public Enum EmployeePin
            branchcustomerid
            branchid
            billtocustomerid
            branchname
            customerid
            customername
            remarks
        End Enum
    End Class
    Public Class PinResetReasonCollection
        Inherits ArrayList
        Public Enum PinResetReason
            pinresetreasonid
            reason
            branchid
            branchname
            remarks
        End Enum
    End Class
    Public Class EmployeePinResetCollection
        Inherits ArrayList
        Public Enum EmployeePinReset
            resetemployeepinid
            branchid
            employeeid
            locktypeid
            oldpin1
            oldpin2
            oldpin3
            oldpin4
            remarks
            keypad
            branchname
            fname
            locktypename
            resetpinid
        End Enum
    End Class
    Public Class ATmMachineTypeCollection
        Inherits ArrayList
        Public Enum ATmMachineType
            atmmachinetypeid
            atmmachinetype
            remarks
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class ParametersCollection
        Inherits ArrayList
        Public Enum Parameters
            code
            param
            status
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class AtmModelSeriesCollection
        Inherits ArrayList
        Public Enum AtmModelSeries
            atmmodelseriesid
            atmmodelid
            atmmodelcode
            atmseries
            remarks
        End Enum
    End Class
    Public Class OnHoldAtmCollection
        Inherits ArrayList
        Public Enum OnHoldAtm
            atmid
            atmnumber
        End Enum
    End Class
    Public Class AtmRemoveCollection
        Inherits ArrayList
        Public Enum AtmRemove
            routeid
            runno
            branchid
            customerid
            shiftid
            atmid
        End Enum
    End Class
    Public Class AtmLockTypeCollection
        Inherits ArrayList
        Public Enum AtmLockType
            atmlockid
            atmid
            isupper
            locktypeid
            locktypecode
            route
            flm
            serial
            remarks
        End Enum
    End Class
    Public Class MasterRunAtmRemoveCollection
        Inherits ArrayList
        Public Enum MasterRunAtmRemove
            routeid
            timezoneid
            dayno
            runno
            shiftid
            masterrunatmid
            atmid
            arrivaltime
            servicetypeid
            atmnumber
            branchcode
            branchname
            customername
            masterrunid
            branchid
            customerid
        End Enum
    End Class
    Public Class DailyRunCollection
        Inherits ArrayList
        Public Enum DailyRun
            branchid
            branchcode
            branchname
            branchrouteid
            routeid
            routeno
            remarks
        End Enum
    End Class
    Public Class ComodityCollection
        Inherits ArrayList
        Public Enum Comodity
            comodityid
            comodity
            remarks
            addedby
            addedon
        End Enum
    End Class
    Public Class DailyRunListCollection
        Inherits ArrayList
        Public Enum DailyRunList
            dailyrunid
            branchid
            rundate
            dayno
            runno
            runamt
            shiftid
            starttime
            endtime
            vehicleid
            atmofficer1empid
            atmofficer2empid
            remarks
            branchcode
            branchname
            timezoneid
            timezone
            shiftname
            employeecode
            fname
            lname
            mname
            atmoff2code
            atmoff2fname
            atmoff2lname
            atmoff2mname
            vehicleno

            dailyrunatmid
            atmid
            arrivaltime
            servicetypeid
            atmamount
            isfinalised
            atmnumber
            landmarkname
            customername
            lowerlocktypeid
            lowerlocktypecode
            upperlocktypeid
            upperlocktypecode
            runtypeid
            runtype
            iscompleted
            statusid
            isclose
            locktypecode
            runtyperemarks
        End Enum
    End Class
    Public Class StopTypeCollection
        Inherits ArrayList
        Public Enum stoptypecollection
            stoptypeid
            stoptypename
            remarks
        End Enum 'HoldCode
    End Class
    Public Class EmpSubDesgCollection
        Inherits ArrayList
        Public Enum empsubdesgcollection
            subdesgid
            subdesg
            remarks
        End Enum 'HoldCode
    End Class
    Public Class EmpDesgMapCollection
        Inherits ArrayList
        Public Enum empdesgMapcollection
            desgmapid
            subdesgid
            employeetype
            subdesg
            employeetypeid

        End Enum 'HoldCode
    End Class
    Public Class AtmLevelCollection
        Inherits ArrayList
        Public Enum AtmLevel
            atmlevelid
            atmlevel
            atmid
            locationid
            landmarkid
            atmsiteid

        End Enum 'HoldCode
    End Class
    Public Class PendingCallsCollection
        Inherits ArrayList
        Public Enum PendingCalls
            flmcallid
            atmid
            atmnumber
            custatmnumber
            notifytime
            dispatchtime
            rundate
            runno
            stopname
            servicetype
            statusname
            ldate
            masterrunid
            empposition
        End Enum
    End Class
    Public Class UserStatusCollection
        Inherits ArrayList
        Public Enum UserStatus

            username
            logintime
            logouttime
            userip
            islogin
            employeename
            branchname


        End Enum 'HoldCode
    End Class
    Public Class AddAtmMRCollection
        Inherits ArrayList
        Public Enum AddAtmMR
            routeid
            dayno
            runno
            shiftid
            masterrunatmid
            atmid
            arrivaltime
            servicetypeid
            atmnumber
            branchcode
            branchname
            customername
            masterrunid
            branchid
            customerid
        End Enum
    End Class
    Public Class AddAtmMR
        Inherits ArrayList
        Public Enum AddAtmMR
            atmid
            atmnumber
        End Enum
    End Class
    Public Class ConfigSettingCollection
        Inherits ArrayList
        Public Enum Configsetting
            code
            expiryduration
            askingduration
            paramid
        End Enum
    End Class
    Public Class RouteLiabcollection
        Inherits ArrayList
        Public Enum RouteLiabc
            dailyrunatmid
            dailyrunid
            atmid
            arrivaltime
            servicetypeid
            atmamount
            remarks
            branchid
            rundate
            dayno
            runno
            runamt
            shiftid
            starttime
            endtime
            isfinalised
            atmnumber
            landmarkname
            customername
            lowerlocktypeid
            lowerlocktypecode
            lowerlockserial
            upperlocktypeid
            upperlocktypecode
            upperlockserial
            updated
            locationname
            distkmfrombranch
            iscompleted
            statusid
            customerid
        End Enum
    End Class
    Public Class IndividualLockCloseCollection
        Inherits ArrayList
        Public Enum IndividualLockClose
            dailyrunatmid
            auditcount
            atmnumber
            rsp1
            seal
        End Enum 'HoldCode
    End Class 'HoldCodeCollection
    Public Class DailyRunEmailCollection
        Inherits ArrayList
        Public Enum RouteLiabc
            dailyrunid
            dailyrunatmid
            km
            arrivaltime
            departuretime
            closeseal
            auditcount
            atmid
            atmnumber
            atmsite
            statusid
            rundate
            upperlockid
            lowerlockid
            atmofficer1name
            rsp1
            rsp2
            comodity
            oper
            parcelvalue
            comodityid
            servicetype
            servicetypeid
            quantity
            isCounted
            oprresult
            branchid
            locktypeid
            pin1
            pin2
            pin3
            pin4
            stoptypeid
            ocombo
            isbackupkey
            operators
            PV
            lock1
            lock2
            lock3
            lock4
            swapamount
            repleamount
            atmamount
            Bck
            lockType

        End Enum
    End Class
    Public Class EmailCollection
        Inherits ArrayList
        Public Enum Email
            branchid
            branchcode
            mailid
            cc
            branchmanager
        End Enum 'Email
    End Class

    Public Class FeederBranchCollection
        Inherits ArrayList
        Public Enum FeederBranch
            FeederBranchId
            FeederBranch
            customername
            billtocustomer
            branchid
            branchname
            billtocustomerid
        End Enum 'HoldCode
    End Class 'HoldCodeCollection


    Public Class ActivityCollection
        Inherits ArrayList
        Public Enum Activity
            ActivityCode
            ActivityyName
            remarks
            lobid
            lob
        End Enum 'HoldCode
    End Class 'HoldCodeCollection

    Public Class LoginuserCollection
        Inherits ArrayList 'we use arraylist if we want to show data in multiple format e.g int,char
        Public Enum loginuser 'we use enum if we want to show data in multiple format e.g int,char
            userloginname
            userloginid
            userlogindatetime
            loginbyuserid
            loginbyusername
            logoutbyuserid
            logoutbyusername
            userlogoutdatetime
            logindatetime
            logoutdatetime
            fullname
            mname
            lname
            fname
            userid
            employeetype
            Checkindatetime
            branchname
            Checkoutdatetime
            checkinempname
            '_userloginname = userloginname
            '_loginbyusername = loginbyusername
            '_logoutbyusername = logoutbyusername
        End Enum
    End Class
    'Public Class BranchCollection
    '    Inherits ArrayList
    '    Public Enum Branch
    '        BranchID
    '        branchcode
    '        BranchName
    '        cityid
    '        cityname
    '        remarks
    '    End Enum 'Branch
    'End Class
    'Public Class dsgnCollection
    '    Inherits ArrayList
    '    Public Enum dsgn
    '        employeetypeid
    '        parentid
    '        employeetype
    '        remarks
    '    End Enum 'HoldCode
    'End Class 'HoldCodeCollection
    Public Class LoginuserCollection2
        Inherits ArrayList 'we use arraylist if we want to show data in multiple format e.g int,char
        Public Enum loginuser2 'we use enum if we want to show data in multiple format e.g int,char
            employeeid
            Checkindatetime
            branchname
            Checkoutdatetime
            fullname
            mname
            lname
            fname
            checkinempname
            IsCheck
            employeetype

            'branch
            'fname
            'mname
            'logindatetime
            'logoutdatetime
            'userid
            'lname
            'employeeid
            'employeetype
            'Checkindatetime
            'branchname
            'Checkoutdatetime
            'checkoutempname
            'IsCheck
        End Enum
    End Class

    Public Class FillCheckCollection
        Inherits ArrayList 'we use arraylist if we want to show data in multiple format e.g int,char
        Public Enum Check 'we use enum if we want to show data in multiple format e.g int,char
            fullname
            branchname
            fname
            mname
            Checkindatetime
            Checkoutdatetime
            employeeid
            lname
            checkinempname
            checkoutempname
            employeetype
            ischeck
        End Enum
    End Class
    Public Class SharedResourcesCollection
        Inherits ArrayList 'we use arraylist if we want to show data in multiple format e.g int,char
        Public Enum SharedResources 'we use enum if we want to show data in multiple format e.g int,char
            branchid
            branchname
            sharedbranchid
            sharedbranchstateid
            isatmosharing
            isgunmansharing
            isdriversharing
            isloadersharing
            ishirvehiclesharing
            issecvehiclesharing
            ispubvehiclesharing
        End Enum
    End Class
    Public Class SpokeLocationCollection
        Inherits ArrayList
        Public Enum SpokeLocation
            spokelocationid
            branchid
            branchname
            spokelocation
            query
            addedby
            modifiedby
        End Enum 'HoldCode
    End Class
    Public Class MasterRunCollection
        Inherits ArrayList
        Public Enum MasterRun
            routeid
            routeno
        End Enum 'MasterRunCol
    End Class 'MasterRunCollection

    Public Class ATMOCollection
        Inherits ArrayList
        Public Enum ATMO
            atmoid
            atmoname
            atmocode
        End Enum
    End Class

    Public Class IndentCollection
        Inherits ArrayList
        Public Enum Indents
            indentid
            customerid
            customername
            billtocustomerid
            billtocustomer
            branchid
            branchname
            custatmnumber
            indentDate
            replenishMentDate
            requestedamount
            Deno2000
            Deno1000
            Deno500
            Deno100
            Deno50
            Orderno
        End Enum
    End Class
    Public Class AgencyCollection
        Inherits ArrayList
        Public Enum Agency
            agencyid
            agencyname
            agencycode
            agencytype
        End Enum
    End Class
    Public Class VehicleOptionCollection
        Inherits ArrayList
        Public Enum VehicleOption
            vehicleoptionid
            vehicleoption
            Remarks
            addedby
            modifiedby
            modifiedon
        End Enum 'VehicleOption
    End Class 'VehicleOptionCollection
    Public Class VendorCollection
        Inherits ArrayList
        Public Enum Vendor
            branchid
            vendorid
            vendorname
            addr1
            addr2
            phone
            ext
            mobile
            fax
            contactperson1
            contactperson2
            Accountcode
        End Enum

    End Class
    Public Class VehicleCollection
        Inherits ArrayList
        Public Enum Vehicle
            VehicleId
            VehicleNo
            typeid
            typename
            statusid
            statusname
            companyid
            companyname
            registrationno
            purchasedate
            registrationdate
            engineno
            chasisno
            batteryno
            remarks
            vehicletype
            vendorname
            vendorid
            vehicleoption
            vehicleoptionid
            hirefromdate
            hiretodate
        End Enum 'Vehicle
    End Class 'VehicleCollection
    Public Class HiredVehicleCollection
        Inherits ArrayList
        Public Enum HiredVehicle
            vehicleid
            vehicleno
            fueltypeid
            vehiclemodelid
            vendorid
            hiredate
            hirefromdate
            hiretodate
            remarks
            branchid
            vehicleoptionid
            vehicleoption
        End Enum 'Vehicle
    End Class 'VehicleCollection

    Public Class CompanyCollection
        Inherits ArrayList
        Public Enum Company
            Companyid
            CompanyName
        End Enum 'Company
    End Class 'CompanyCollection
    Public Class FuelTypeCollection
        Inherits ArrayList
        Public Enum FuelType
            fulename
            fuelid
            parentid
            unitid
            unitname
            accountcode
        End Enum
    End Class
    Public Class FuelCollection
        Inherits ArrayList
        Public Enum Fuel
            fuelid
            fuelname
        End Enum 'Fuel
    End Class 'FuelCollection
    Public Class VehicleTypeCollection
        Inherits ArrayList
        Public Enum VehicleType
            TypeId
            TypeName
        End Enum 'VehicleType
    End Class 'VehicleTypeCollection
    Public Class VehicleHistoryCollection
        Inherits ArrayList
        Public Enum VehicleHistory
            'TaskID
            'LoadID
            'ProductSKU
            'CurrentLocation
            'ShipmentURL
            'DestinationID
            'DestinationName
            'Priority
            'InsertTimeStamp
            vehicleid
            vehicleno
            branchid
            branchname
            companyname
            optionid
            optionname
            donedate
            duedate
            remarks
            isduedone
            ismonthend
        End Enum 'Task
    End Class 'TaskCollection

 Public Class SLATypeCollection
        Inherits ArrayList
        Public Enum SLAType
            SLAid
            BilltoCustomerId
            BilltoCustomer
            ServiceCustomerid
            ServiceCustomer
            SLAType
        End Enum
    End Class
    Public Class VehicleInOutCollection
        Inherits ArrayList
        Public Enum VehicleInOut
            VehicleInOutid
            Rundate
            Branchid
            Branchname
            Vehicleid
            VehicleNo
            VendorOuTime
            VendorOutKm
            BranchInTime
            BranchInKm
            BranchOutTime
            BranchOutKm
            VendorInTime
            VendorInKm
        End Enum
    End Class

    Public Class GST_BiilToCustomerCollection
        Inherits ArrayList
        Public Enum GST_BiilToCustomer
            billtocustomerid
            billtocustomer
            stateid
            statename
            address
            GSTIN
            PAN
            BANKDetails
            GSTRegister
            BankName
            AccountNo
            IFSCCd
        End Enum
    End Class
End Namespace 'BrinksArya.BusinessLogicLayer.Collections


