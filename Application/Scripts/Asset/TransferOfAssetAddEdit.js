var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;

$(document).ready(function () {
    $("#Department , #AllocatedToEmployee , #CurrentStatus  ,#MachineType ,#AssetMergeCode,#ApprovedBy ,#RequestBy").kendoDropDownList({
        filter: "contains",
    });
    var RolesBound = $.Deferred();
    if (CheckView != 'Edit') {
        GetCode();
        if (Culture == "Urdu")
            Dateformate = "dd/MM/yyyy";
        else
            Dateformate = "MM/dd/yyyy"
        $(".datepicker").kendoDatePicker({

            format: Dateformate,
            value: new Date()
        });
        $(".datepicker").parent().addClass('input--filled');
    }
    else {
        if (Culture == "Urdu")
            Dateformate = "dd/MM/yyyy";
        else
            Dateformate = "MM/dd/yyyy"
        $(".datepicker").kendoDatePicker({

            format: Dateformate,           
        });
        $(".datepicker").parent().addClass('input--filled');
    }
    $('#PurchasePrice').keypress(function (event) {
        return isNumber(event, this)
    });
    BindValidation();

    if (CheckView == 'Edit') {
        GetAssetAutoFillData($('#AssetMergeCode'));
    }
    

})

function isNumber(evt, element) {

    var charCode = (evt.which) ? evt.which : event.keyCode
    if (
     
      (charCode != 46 || $(element).val().indexOf('.') != -1) && // “.” CHECK DOT, AND ONLY ONE.
      (charCode < 48 || charCode > 57))
        return false;

    return true;
}

function SaveAssetTransfer() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'AssetTransferSaveAddEdit',
            data: $("form#frmSaveAssetTransfer").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomAssetTransferAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomAssetTransferAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                }
                else if (data.result == 2) {
                    $('#CustomAssetTransferAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomAssetTransferAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                }
                else {
                    HidePreLoader();
                    ShowAlert('Please Try Again Later');
                }

            },
            complete: function () {
                _flagFormChanged = false;
                HidePreLoader();
            },
            error: function (xhr, status, error) {
                HidePreLoader();
                var err = eval("(" + xhr.responseText + ")");
                console.log(err.message);
            }
        });
    }



}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetAssetTransferCount",
        dataType: "json",
        success: function (response) {
            $('#AssetCode').val(response);
            $('#AssetCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Asset/AddEdit?id=" + e
}

function RedirectToList() {
    window.onbeforeunload = null;
    window.location.href = '/Asset/TransferOfAssetList';
}

function UnsaveChanges() {
    if ($('input, select').hasClass('DataChanged') == true) {
        $('#lblConfirmMessage').text(UnsaveChangesMsg);

        $('#btnConfirmYes').unbind("click");
        $('#btnConfirmYes').click(function () {
            window.onbeforeunload = null;
            $('#AlterConfirm').modal('hide');
            RedirectToList();
            return true;
        });
        $('#btnConfirmNo').unbind("click");
        $('#btnConfirmNo').click(function () {
            $('#AlterConfirm').modal('hide');
            return true;
        });
        $('#AlterConfirm').modal({ backdrop: 'static', keyboard: false }, 'show');

        return false;
    }
    else
        RedirectToList();
}

function GetEmployee(obj) {

    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetEmployeeByDepart",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {

                $("#AllocatedToEmployee").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
                    dataSource: response,
                    filter: "contains",
                    optionLabel: '---Select---',
                });
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
}

function GetAssetAutoFillData(obj) {
    var _Assetcode = $(obj).val();
    if (_Assetcode != "") {
        $.ajax({
            type: "GET",
            url: "GetAssetAutoFillData",
            data: { Assetcode: _Assetcode },
            dataType: "json",
            success: function (response) {
                               
                $('#AssetName').val(response[0].AssetName);
                $('#AssetName').parent().addClass('input--filled');

                $('#DptName').val(response[0].DpttName);
                $('#DptName').parent().addClass('input--filled');

                $('#AssetLocations').val(response[0].AssetLocation);
                $('#AssetLocations').parent().addClass('input--filled');

                $('#EmpName').val(response[0].EmpName);
                $('#EmpName').parent().addClass('input--filled');

                $('#PCurrentStatus').val(response[0].CurrentStatus);
                $('#PCurrentStatus').parent().addClass('input--filled');

                //$('#ItemIssuanceID').val(response[0].PurchaseOrderMasterID)
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
    else {
        window.onbeforeunload = null;
        // window.location.href = '/IssuanceReceipt/AddEdit';
    }

}