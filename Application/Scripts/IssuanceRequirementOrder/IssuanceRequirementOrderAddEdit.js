
var Dateformate = "";
var SelectedDate = "";
var _PendingOrderId = "";
var ItemDetail = [];
var count = 0;
var PurchaseMasterOrderId = 0;
var MergeOrderId = "";
var AssetMergeOrderId = "";
var ReceiptNo = "";
var RequestQty = 0;
var AssetRequestQty = 0;
$(document).ready(function () {


    //if (OrderDate == "")
    //    SelectedDate = new Date();
    //else
    //    SelectedDate = OrderDate.split(' ')[0];

    //if (OrderId == "")
    //    _PendingOrderId = 0;
    //else
    //    _PendingOrderId = OrderId;

    $("#UnitMeasures,#PurchaseItem, #RequestBy, #Department, #SupplierId, #ReceivedBy ,#ServicesType ,#IssuanceProcess ,#EmployeeID ,#ddlIssuanceReceiptNo ,#ddlListRequestOrderNo ,#AsssetRQOrderNo").kendoDropDownList({
        filter: "contains",
    });

    $('#AsssetRQOrderNo').data("kendoDropDownList").wrapper.hide();
    $('#RequestQuantity').keypress(function (event) {
        return OnlyIntNumber(event, this)
    });
    $('#Rate').keypress(function (event) {
        return OnlyIntNumber(event, this)
    });
    $(".datepicker").kendoDatePicker({

        format: Dateformate,
        value: new Date()

    });
    $(".datepicker").parent().addClass('input--filled');
    //if (PageView == 'Add')
    //    GetRequestNo();
    //else {
    //    $('#Rate').val('').parent().removeClass('input--filled');
    //    $('#RequestQuantity').val('').parent().removeClass('input--filled');
    //    $('#btnDone').css('display', 'inline');
    //}
    GetCode();
    LoadGridPurchaseDetail(_PendingOrderId);

    $('#isChecked').change(function (event) {
        if ($(this).is(':checked')) {
            $('#ddlListRequestOrderNo').data("kendoDropDownList").wrapper.show();
            $('#AsssetRQOrderNo').data("kendoDropDownList").wrapper.hide();
            $('#AsssetRQOrderNo').data("kendoDropDownList").text('---Select---');
            $('#IssuanceItemgrid').kendoGrid('destroy').empty();
            LoadGridPurchaseDetail(_PendingOrderId);
        }
        else {
            $('#ddlListRequestOrderNo').data("kendoDropDownList").wrapper.hide();
            $('#AsssetRQOrderNo').data("kendoDropDownList").wrapper.show();
            $('#ddlListRequestOrderNo').data("kendoDropDownList").text('---Select---');
            $('#IssuanceItemgrid').kendoGrid('destroy').empty();
            LoadGridAssetPurchaseDetail(_PendingOrderId);
        }
    });

})

function OnlyIntNumber(evt, element) {

    var charCode = (evt.which) ? evt.which : event.keyCode
    if (

      (charCode < 46 || charCode > 57))
        return false;

    return true;
}


function LoadGridPurchaseDetail(ID) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllItemReqDetailOrderList',
                data: function () {
                    return {
                        MergeOrderId: ID
                    };
                },
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#IssuanceItemgrid .k-grid-content table tr').length == 0)
                        $('#IssuanceItemgrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
                },
                cache: false
            }
        },
        schema: {
            data: function (resst) {
                return resst;
            },
            total: function (resst) {
                return resst.length; // total number of items
            },
            model: {
                fields: {
                    CreatedDate: { type: "date" }
                }
            }
        },
        serverFiltering: false,
        //pageSize: 15
    });
    function onGridDataBound(e) {
        if (e.sender.dataSource.view().length == 0) {
            $('.k-pager-info').hide();
        } else {
            $('.k-pager-info').show();
        }
    }
    $("#IssuanceItemgrid").kendoGrid({
        dataSource: dataSource,
        scrollable: false,
        sortable: true,
        pageable: false,
        noRecords: {
            template: "No data available"
        },
        pageable: {

            messages: {
                empty: "" + NoRecordFound + ""
            }
        },
        dataBound: function (e) { onGridDataBound(e) },
        rowTemplate: kendo.template($("#ItemReqItemTemplate").html()),
        columns: [
            {
                field: "Name",
                title: POItemName,
            },
            {
                field: "UnitMeasures",
                title: UnitMeasure,
            },
            {
                field: "RQRequestQuantity",
                title: RequirementQuantity,
            },
            {
                field: "ApprovedQuantity",
                title: ItemProvidedQuantity,
            },
            {
                field: "RQRate",
                title: PORate,
            },
            {
                field: "DiscountRate",
                title: DiscountRate,
            },
            {
                field: "TotalRate",
                title: TotalRate,
            },
            {
                field: " ",
                title: Action,

            }

        ]
    });
    setTimeout(function () {
        var dataSource = $("#IssuanceItemgrid").data("kendoGrid").dataSource,
        total = dataSource.total();
        dataSource.pageSize(total);
    }, 3000);
}

function LoadGridAssetPurchaseDetail(ID) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllAssetReqDetailOrderList',
                data: function () {
                    return {
                        MergeOrderId: ID
                    };
                },
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#IssuanceItemgrid .k-grid-content table tr').length == 0)
                        $('#IssuanceItemgrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
                },
                cache: false
            }
        },
        schema: {
            data: function (resst) {
                return resst;
            },
            total: function (resst) {
                return resst.length; // total number of items
            },
            model: {
                fields: {
                    CreatedDate: { type: "date" }
                }
            }
        },
        serverFiltering: false,
        //pageSize: 15
    });
    function onGridDataBound(e) {
        if (e.sender.dataSource.view().length == 0) {
            $('.k-pager-info').hide();
        } else {
            $('.k-pager-info').show();
        }
    }
    $("#IssuanceItemgrid").kendoGrid({
        dataSource: dataSource,
        scrollable: false,
        sortable: true,
        pageable: false,
        noRecords: {
            template: "No data available"
        },
        pageable: {

            messages: {
                empty: "" + NoRecordFound + ""
            }
        },
        dataBound: function (e) { onGridDataBound(e) },
        rowTemplate: kendo.template($("#AssetReqItemTemplate").html()),
        columns: [
            {
                field: "Name",
                title: AssetName,
            },
            {
                field: "UnitMeasures",
                title: UnitMeasure,
            },
            {
                field: "AssetRQRequestQuantity",
                title: RequirementQuantity,
            },
            {
                field: "ApprovedQuantity",
                title: ItemProvidedQuantity,
            },
            {
                field: "AssetRQRate",
                title: PORate,
            },
            {
                field: "TotalRate",
                title: TotalRate,
            },
            {
                field: "AssetRQSupplierTypes",
                hidden: true,
            },
            {
                field: " ",
                title: Action,

            }

        ]
    });
    setTimeout(function () {
        var dataSource = $("#IssuanceItemgrid").data("kendoGrid").dataSource,
        total = dataSource.total();
        dataSource.pageSize(total);
    }, 1000);
}

function CompleteOrder() {
    var OrderNo = $('#AdjustmentOrderNo').val();
    if (CultureType == 'ur-PK')
        $('#CustomItemAlert').find('#divAlertMessage').html(OrderMsg + ' ' + OrderNo);
    else
        $('#CustomItemAlert').find('#divAlertMessage').html(OrderNo + ' ' + OrderMsg);



    $('#CustomItemAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
    $('#CustomItemAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetIssuanceItemCount",
        dataType: "json",
        success: function (response) {

            $('#AdjustmentOrderNo').val(response);
            $('#AdjustmentOrderNo').parent().addClass('input--filled');

            //$('#IssuanceReceiptNo').val(response);
            //$('#IssuanceReceiptNo').parent().addClass('input--filled');

        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function GetRequestNo() {
    $.ajax({
        type: "GET",
        url: "GetIssuanceCollectiveOrderCount",
        dataType: "json",
        success: function (response) {
            $('#AdjustmentOrderNo').val(response);
            $('#AdjustmentOrderNo').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function GetItemRate(obj) {
    $('#Rate').val('');
    $('#Rate').parent().removeClass('input--filled');
    if (obj.value != "") {
        var ID = $(obj).val();
        $.ajax({
            type: "GET",
            url: "GetItemRate",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                if (response != null) {
                    $('#UnitMeasures').data("kendoDropDownList").text(response.UnitMeasures);
                    $('#UnitMeasures').parent().addClass('input--filled');

                    $('#Rate').val(response.Rate);
                    $('#Rate').parent().addClass('input--filled');
                }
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

function ConfirmDeleteOrder(obj) {
    var ItemId = $(obj).attr('data-ItemId');
    $('#CustomAlertIssuanceDelete').find('#divAlertMessage').html(itemDeletemsg);
    $('#CustomAlertIssuanceDelete').find('#btnYes').attr("onclick", "DeletePurchaseOrder('" + ItemId + "')")
    $('#CustomAlertIssuanceDelete').modal('show');
    //  }
}

function ConfirmDeleteAssetOrder(obj) {
    var AssetId = $(obj).attr('data-ItemId');
    $('#CustomAlertIssuanceDelete').find('#divAlertMessage').html(AssetDeletemsg);
    $('#CustomAlertIssuanceDelete').find('#btnYes').attr("onclick", "DeleteAssetPurchaseOrder('" + AssetId + "')")
    $('#CustomAlertIssuanceDelete').modal('show');
    //  }
}

function DeletePurchaseOrder(ItemId,SupplierTypes) {
    $.ajax({
        type: "POST",
        url: 'DeleteIssuanceReqDetailItem',
        data: { Id: ItemId, MOId: MergeOrderId},
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
          
        },
        complete: function () {
            _flagFormChanged = false;
            HidePreLoader();
            LoadGridPurchaseDetail(MergeOrderId)
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });

}

function DeleteAssetPurchaseOrder(AssetId) {
    $.ajax({
        type: "POST",
        url: 'DeleteAssetIssuanceReqDetailItem',
        data: { Id: AssetId, MOId: AssetMergeOrderId },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {

        },
        complete: function () {
            _flagFormChanged = false;
            HidePreLoader();
            LoadGridAssetPurchaseDetail(AssetMergeOrderId)
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });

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

                $("#ReceivedBy").kendoDropDownList({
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

function RedirectToList() {
    //window.location.href = '/PurchaseOrder/PurchaseOrderList';
    location.reload();
}

function GetReceiptAutoFillData(obj) {
    var ID = $(obj).val();
    PurchaseMasterOrderId = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetReceiptAutoFillData",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                $('#ddlListRequestOrderNo').data("kendoDropDownList").text(response[0].RQRequestNumber);
                $('#ddlListRequestOrderNo').parent().addClass('input--filled');

                MergeOrderId = $('#ddlListRequestOrderNo').data("kendoDropDownList").text()

                $('#Department').data("kendoDropDownList").text(response[0].DepartmentName);
                $('#Department').parent().addClass('input--filled');

                $("#RequestDate").data("kendoDatePicker").value(response[0].CreatedDate);

                $('#Explanation').val(response[0].Explanation);
                $('#Explanation').parent().addClass('input--filled');

               // $('#ddlIssuanceReceiptNo').data("kendoDropDownList").text(response[0].IssuanceReceiptNo);
                $("select[id=ddlIssuanceReceiptNo] :selected").text()

                LoadGridPurchaseDetail(MergeOrderId)
                PurchaseMasterOrderId = MergeOrderId;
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
        //window.location.href = '/IssuanceRequirementOrder/AddEdit';
}
   
}

function UpdateItem(obj) {
    $('#UpdateQuantity').modal('show');
    $('#UpateQuanity').val($(obj).parent().parent().children()[3].innerText);
    $('#ItemId').val($(obj).attr('data-ItemId'));
    $('#Update_type').val($(obj).attr('data-type'));
    $('#UnitID').val($(obj).attr('data-UnitId'));
    $('#UnitPrice').val($(obj).attr('data-rate'));
    //MergeOrderId = $(obj).parent().parent().parentsUntil('.k-detail-row').parent().prev().children()[1].innerHTML;
    MergeOrderId = $('#ddlListRequestOrderNo').data("kendoDropDownList").text();
    RequestQty = $(obj).parent().parent().children()[2].innerText;
}

function UpdateAsset(obj) {
    $('#UpdateAssetQuantity').modal('show');
    $('#UpateAssetQuanity').val($(obj).parent().parent().children()[3].innerText);
    $('#ItemId').val($(obj).attr('data-ItemId'));
    $('#Update_type').val($(obj).attr('data-type'));
    $('#AssetID').val($(obj).attr('data-UnitId'));
    $('#UnitPrice').val($(obj).attr('data-rate'));
    //MergeOrderId = $(obj).parent().parent().parentsUntil('.k-detail-row').parent().prev().children()[1].innerHTML;
    AssetMergeOrderId = $('#AsssetRQOrderNo').data("kendoDropDownList").text();
    AssetRequestQty = $(obj).parent().parent().children()[2].innerText;
}

function UpdateOrder() {
    var ItemId = 0;//$('#ItemId').val();
    var ItemQuantity = $('#UpateQuanity').val().trim();
    var type = $('#Update_type').val();
    var UnitPrice = $('#UnitPrice').val();
    var UnitId = $('#UnitID').val();
    $.ajax({
        type: "POST",
        url: 'UpdateOrder',
        data: { Id: UnitId, Quantity: ItemQuantity , MergeOrderId: PurchaseMasterOrderId},
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            if (data.Item) {
                $('#UpdateQuantity').modal('hide');
                $('#CustomItemAlert').find('#divAlertMessage').html(data.Msg);
                //$('#CustomItemAlert').find('#btnOk').unbind('click');
                $('#CustomItemAlert').find('#btnOk').attr("onclick", "LoadGridPurchaseDetail(PurchaseMasterOrderId)")
                $('#CustomItemAlert').modal('hide');
            }

        },
        complete: function () {
            HidePreLoader();
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
    //location.reload()
    LoadGridPurchaseDetail(PurchaseMasterOrderId);
}

function UpdateAssetOrder() {
    var ItemId = 0;//$('#ItemId').val();
    var ItemQuantity = $('#UpateAssetQuanity').val().trim();
    var type = $('#Update_type').val();
    var UnitPrice = $('#UnitPrice').val();
    var UnitId = $('#AssetID').val();
    $.ajax({
        type: "POST",
        url: 'UpdateAssetOrder',
        data: { Id: UnitId, Quantity: ItemQuantity, AssetMergeOrderId: AssetMergeOrderId },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            if (data.Item) {
                $('#UpdateAssetQuantity').modal('hide');
                $('#CustomItemAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomItemAlert').find('#btnOk').unbind('click');
                $('#CustomItemAlert').find('#btnOk').attr("onclick", "LoadGridAssetPurchaseDetail('"+AssetMergeOrderId+"')")
                $('#CustomItemAlert').modal('hide');
            }

        },
        complete: function () {
            HidePreLoader();
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
    //location.reload()
    LoadGridAssetPurchaseDetail(AssetMergeOrderId);
}

function SaveIssuanceRequirementOrder() {
    if (validateData()) {
         var array = [];
        $('[data-save="true"]').each(function (index, row) {

            if ($(this).children().eq(0).attr('data-ItemId') != '') {

                array.push({ ID: $(this).children().eq(0).attr('data-ItemId'), Name: $(this).children().eq(0).text(), UnitMeasures: $(this).children().eq(1).text(), ApprovedQuantity: $(this).children().eq(3).text(), Rate: $(this).children().eq(4).text(), Discounts: $(this).children().eq(5).text(), TotalRate: $(this).children().eq(6).text(), SupplierTypes: $(this).children().eq(7).text() })
            }

        });
       
        var newpar = JSON.stringify(array);
        if ($('#ddlIssuanceReceiptNo').val())
        {
         ReceiptNo = $("select[id=ddlIssuanceReceiptNo] :selected").text()
        }

        if (array.length > 0) {
        $.ajax({
            type: "POST",
            url: 'SaveAddEdit',
            data: $("form#frmSaveIssuanceRequirementOrder").serialize() + "&List=" + newpar + '&ReciptNo=' + ReceiptNo,      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.RequestNumber != '') {
                    $('#AdjustmentOrderNo').val(data.RequestNumber);
                }
                if (data != null) {
                    $('#CustomSaveAlertMsg').find('#divAlertMessage').html(IssuanceItemReqAdd);
                    $('#CustomSaveAlertMsg').modal({ backdrop: 'static', keyboard: false }, 'show');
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
        else {
            ShowAlert('Please give atleast one access.');
        }
    }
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

function RedirectToList() {
    window.onbeforeunload = null;
    window.location.href = '/IssuanceRequirementOrder/AddEdit';
}

function GetReqOrderAutoFillData(obj) {
    $('#ddlIssuanceReceiptNo').val("").data("kendoDropDownList").text("---Select---")
    var ID = $(obj).val();
    PurchaseMasterOrderId = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetReqOrderAutoFillData",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                if (response[0].RQItemReceiptNo != null) {
                    $('#ddlIssuanceReceiptNo').data("kendoDropDownList").text(response[0].RQItemReceiptNo);
                    $('#ddlIssuanceReceiptNo').parent().addClass('input--filled');                   
                }
                else {
                    $('#ddlIssuanceReceiptNo').data("kendoDropDownList").text("---Select---")
                }

                $('#Department').data("kendoDropDownList").text(response[0].DepartmentName);
                $('#Department').parent().addClass('input--filled');

                $('#EmployeeID').data("kendoDropDownList").value(response[0].RQEmployeeID);
                $('#EmployeeID').parent().addClass('input--filled');

                $('#IssuanceProcess').data("kendoDropDownList").value(response[0].RQIssuanceProcess);
                $('#IssuanceProcess').parent().addClass('input--filled');

                $("#RequestDate").data("kendoDatePicker").value(response[0].RQCreatedDate);

                $('#Explanation').val(response[0].RQExplanation);
                $('#Explanation').parent().addClass('input--filled');



                //$('#ItemIssuanceID').val(response[0].PurchaseOrderMasterID)
            },
             complete: function (e) {
                 //$('#EmployeeID').data("kendoDropDownList").value(e[0].RQEmployeeID);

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
        //window.location.href = '/IssuanceReceipt/AddEdit';
    }
    $('#IssuanceItemgrid').data("kendoGrid").destroy();
    LoadGridPurchaseDetail(ID)
}

function GetAssetReqOrderAutoFillData(obj) {
    $('#ddlIssuanceReceiptNo').val("").data("kendoDropDownList").text("---Select---")
    var ID = $(obj).val();
    PurchaseMasterOrderId = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetAssetReqOrderAutoFillData",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                if (response[0].AssetRQItemReceiptNo != null) {
                    $('#ddlIssuanceReceiptNo').data("kendoDropDownList").text(response[0].AssetRQItemReceiptNo);
                    $('#ddlIssuanceReceiptNo').parent().addClass('input--filled');
                }
                else {
                    $('#ddlIssuanceReceiptNo').data("kendoDropDownList").text("---Select---")
                }

                $('#Department').data("kendoDropDownList").text(response[0].DepartmentName);
                $('#Department').parent().addClass('input--filled');

                $('#EmployeeID').data("kendoDropDownList").value(response[0].AseetRQEmployeeID);
                $('#EmployeeID').parent().addClass('input--filled');

                $('#IssuanceProcess').data("kendoDropDownList").value(response[0].AssetRQIssuanceProcess);
                $('#IssuanceProcess').parent().addClass('input--filled');

                $("#RequestDate").data("kendoDatePicker").value(response[0].AssetRQCreatedDate);

                $('#Explanation').val(response[0].AssetRQExplanation);
                $('#Explanation').parent().addClass('input--filled');

                AssetMergeOrderId = PurchaseMasterOrderId;


                //$('#ItemIssuanceID').val(response[0].PurchaseOrderMasterID)
            },
            complete: function (e) {
                //$('#EmployeeID').data("kendoDropDownList").value(e[0].RQEmployeeID);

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
        //window.location.href = '/IssuanceReceipt/AddEdit';
    }
    $('#IssuanceItemgrid').data("kendoGrid").destroy();
    LoadGridAssetPurchaseDetail(ID)
}

$("#UpateQuanity").bind('keyup', function () {
    if ($(this).val() > RequestQty) {

        $('#CustomItemAlert').find('#divAlertMessage').html(IssuanceQtyExceedsMsg);
        $('#CustomItemAlert').find('#btnOk').unbind('onclick')
        $('#CustomItemAlert').find('#btnOk').attr('onclick', ' $("#CustomItemAlert").modal("hide")');
        $('#CustomItemAlert').modal({ backdrop: 'static', keyboard: false }, 'show')
        $(this).addClass('input-validation-error');
        $(this).val('');
    }
});

$("#UpateAssetQuanity").bind('keyup', function () {
    if ($(this).val() > AssetRequestQty) {

        $('#CustomItemAlert').find('#divAlertMessage').html(IssuanceQtyExceedsMsg);
        $('#CustomItemAlert').find('#btnOk').unbind('onclick')
        $('#CustomItemAlert').find('#btnOk').attr('onclick', ' $("#CustomItemAlert").modal("hide")');
        $('#CustomItemAlert').modal({ backdrop: 'static', keyboard: false }, 'show')
        $(this).addClass('input-validation-error');
        $(this).val('');
    }
});
