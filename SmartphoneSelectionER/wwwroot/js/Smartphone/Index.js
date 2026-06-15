function updateRanking() {
    var priceWeight = parseFloat($('#priceWeight').val()) || 0;
    var cameraWeight = parseFloat($('#cameraWeight').val()) || 0;
    var batteryWeight = parseFloat($('#batteryWeight').val()) || 0;
    var performanceWeight = parseFloat($('#performanceWeight').val()) || 0;

    $.ajax({
        url: '/Smartphone/GetRankingAjax',
        type: 'GET',
        data: {
            priceWeight: priceWeight,
            cameraWeight: cameraWeight,
            batteryWeight: batteryWeight,
            performanceWeight: performanceWeight
        },
        success: function (data) {
            var tbody = $('#rankingTableBody');
            tbody.empty();

            $.each(data.smartphones, function (index, phone) {
                var rankBadge = '';
                if (phone.rank === 1) rankBadge = '<span class="badge badge-gold">🥇 ' + phone.rank + '</span>';
                else if (phone.rank === 2) rankBadge = '<span class="badge badge-silver">🥈 ' + phone.rank + '</span>';
                else if (phone.rank === 3) rankBadge = '<span class="badge badge-bronze">🥉 ' + phone.rank + '</span>';
                else rankBadge = '<span>#' + phone.rank + '</span>';

                var row = '<tr>' +
                    '<td style="text-align:center">' + rankBadge + '</td>' +
                    '<td><strong>' + phone.name + '</strong><br/><small class="text-muted">' + phone.brand + '</small></td>' +
                    '<td>' + phone.priceScore.toFixed(2) +
                    '<div class="progress" style="height:5px; margin-top:5px;"><div class="progress-bar bg-success" style="width: ' + (phone.priceScore * 100) + '%"></div></div></td>' +
                    '<td>' + phone.cameraScore.toFixed(2) +
                    '<div class="progress" style="height:5px; margin-top:5px;"><div class="progress-bar bg-info" style="width: ' + (phone.cameraScore * 100) + '%"></div></div></td>' +
                    '<td>' + phone.batteryScore.toFixed(2) +
                    '<div class="progress" style="height:5px; margin-top:5px;"><div class="progress-bar bg-warning" style="width: ' + (phone.batteryScore * 100) + '%"></div></div></td>' +
                    '<td>' + phone.performanceScore.toFixed(2) +
                    '<div class="progress" style="height:5px; margin-top:5px;"><div class="progress-bar bg-danger" style="width: ' + (phone.performanceScore * 100) + '%"></div></div></td>' +
                    '<td><strong class="text-primary">' + phone.finalERScore.toFixed(4) + '</strong>' +
                    '<div class="progress" style="height:8px; margin-top:5px;"><div class="progress-bar bg-primary" style="width: ' + (phone.finalERScore * 100) + '%"></div></div></td>' +
                    '</tr>';
                tbody.append(row);
            });

            $('#topSmartphone').html('<strong>' + data.topSmartphone + '</strong>');
            $('#topScore').text(data.topScore.toFixed(4));

            $('#priceWeightDisplay').text(data.priceWeight.toFixed(2));
            $('#cameraWeightDisplay').text(data.cameraWeight.toFixed(2));
            $('#batteryWeightDisplay').text(data.batteryWeight.toFixed(2));
            $('#performanceWeightDisplay').text(data.performanceWeight.toFixed(2));

            var total = data.priceWeight + data.cameraWeight + data.batteryWeight + data.performanceWeight;
            $('#totalWeight').text(total.toFixed(2));
        },
        error: function (xhr, status, error) {
            console.log("Ajax Error: " + error);
        }
    });
}

$(document).ready(function () {
    updateRanking();
    $('#priceWeight, #cameraWeight, #batteryWeight, #performanceWeight').on('input change', function () {
        updateRanking();
    });
    $('button[type="submit"]').on('click', function (e) {
        e.preventDefault();
        updateRanking();
    });
});