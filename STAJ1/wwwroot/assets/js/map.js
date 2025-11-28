
var map;
var mapConfig = {
    init: {
        addMarker: true,
        addDraw: true,
        addTrack: true,
        addCoordinates: true,
    },
    draw: {
        drawType: null,
        activeDraw: null,
        hasActiveDraw: false,
        highlightList: [],
        highlightStyle: null
    },
    track: null,
    layers: {
        marker: null,
        draw: null,
        track: null
    }
};

initializeMap(mapConfig.init);

function initializeMap(options) {
    addMap();

    if (options.addMarker) addMarkerLayer();
    if (options.addDraw) addDrawLayer();
    if (options.addTrack && typeof addTrackLayer === 'function') addTrackLayer();
    if (options.addCoordinates) addCoordinatesControl();

    setupSearch();
    loadFeatures();
    enableEditing();
}

/* ----------------------
   HARİTA OLUŞTURMA
   ---------------------- */
function addMap() {
    const styles = ['RoadOnDemand', 'Aerial', 'AerialWithLabelsOnDemand', 'CanvasDark', 'OrdnanceSurvey', 'OSM',
        'GoogleRoadNames', 'GoogleRoad', 'GoogleSatellite', 'GoogleHybrid', 'GoogleTerrain', 'GoogleOnlyRoad'];

    const layers = [];
    for (let i = 0; i < styles.length; i++) {
        if (styles[i] == 'OSM')
            layers.push(new ol.layer.Tile({ source: new ol.source.OSM() }));
        else if (styles[i] == 'GoogleRoadNames')
            layers.push(new ol.layer.Tile({ title: "Google Road Names", source: new ol.source.TileImage({ url: 'http://mt1.google.com/vt/lyrs=h&x={x}&y={y}&z={z}' }) }));
        else if (styles[i] == 'GoogleRoad')
            layers.push(new ol.layer.Tile({ title: "Google Road Map", source: new ol.source.TileImage({ url: 'http://mt1.google.com/vt/lyrs=m&x={x}&y={y}&z={z}' }) }));
        else if (styles[i] == 'GoogleSatellite')
            layers.push(new ol.layer.Tile({ title: "Google Satellite", source: new ol.source.TileImage({ url: 'http://mt1.google.com/vt/lyrs=s&x={x}&y={y}&z={z}' }) }));
        else if (styles[i] == 'GoogleHybrid')
            layers.push(new ol.layer.Tile({ title: "Google Hybrid", source: new ol.source.TileImage({ url: 'http://mt1.google.com/vt/lyrs=y&x={x}&y={y}&z={z}' }) }));
        else if (styles[i] == 'GoogleTerrain')
            layers.push(new ol.layer.Tile({ title: "Google Terrain", source: new ol.source.TileImage({ url: 'http://mt1.google.com/vt/lyrs=t&x={x}&y={y}&z={z}' }) }));
        else if (styles[i] == 'GoogleOnlyRoad')
            layers.push(new ol.layer.Tile({ title: "Google Road No Buildings", source: new ol.source.TileImage({ url: 'http://mt1.google.com/vt/lyrs=r&x={x}&y={y}&z={z}' }) }));
        else
            layers.push(new ol.layer.Tile({
                visible: false,
                preload: Infinity,
                source: new ol.source.BingMaps({
                    key: 'Aso3V99XwHkQtuSQFkBiyPP1ADe3JOaHjU1h6qbzY_nB79H78oUR26_CNb5oy0yM',
                    imagerySet: styles[i]
                })
            }));
    }

    const select = document.getElementById('layer-select');
    if (select) {
        function onChange() { for (let i = 0; i < layers.length; i++) layers[i].setVisible(styles[i] === select.value); }
        select.addEventListener('change', onChange);
        onChange();
    }

    map = new ol.Map({
        target: 'map',
        layers: layers,
        view: new ol.View({
            center: ol.proj.fromLonLat([39.56, 35.21]),
            zoom: 5
        }),
        controls: ol.control.defaults({ attribution: false, zoom: true })
    });

    // Click ile feature düzenleme (tıklanan feature'ı aç)
    map.on('singleclick', function (evt) {
        map.forEachFeatureAtPixel(evt.pixel, function (feature) {
            // Eğer bir feature bulunduysa düzenleme modalını aç
            var id = feature.get('id');
            if (!id) return; // sadece DB'den yüklenenleri düzenle
            var name = feature.get('name') || "";
            var geom = feature.getGeometry();
            var type = null;
            if (geom instanceof ol.geom.Point) type = 'Point';
            else if (geom instanceof ol.geom.LineString) type = 'LineString';
            else if (geom instanceof ol.geom.Polygon) type = 'Polygon';

            var coords = [];
            if (type === 'Point') {
                var p = ol.proj.toLonLat(geom.getCoordinates()); coords = [[p[0], p[1]]];
            } else if (type === 'LineString') {
                coords = geom.getCoordinates().map(c => ol.proj.toLonLat(c));
            } else if (type === 'Polygon') {
                coords = geom.getCoordinates()[0].map(c => ol.proj.toLonLat(c));
            }

            // Açılan modal: güncelle modu
            openModalForEdit(id, name, type, coords);
        });
    });
}

/* ----------------------
   DRAW + LAYER KISMI
   ---------------------- */

function addDrawLayer() {
    var mapDrawLayer = new ol.layer.Vector({
        source: new ol.source.Vector({ features: new ol.Collection() }),
        style: new ol.style.Style({
            fill: new ol.style.Fill({ color: 'rgba(70,187,220,.3)' }),
            stroke: new ol.style.Stroke({ color: '#167792', width: 2 }),
            image: new ol.style.Circle({
                radius: 7,
                fill: new ol.style.Fill({ color: '#167792' })
            })
        })
    });

    map.addLayer(mapDrawLayer);
    mapConfig.layers.draw = mapDrawLayer;

    addGeometryControl();
}

function addMarkerLayer() {
    if (mapConfig.layers.marker) return;
    var layer = new ol.layer.Vector({
        source: new ol.source.Vector(),
        style: new ol.style.Style({
            image: new ol.style.Circle({
                fill: new ol.style.Fill({ color: '#e74c3c' }),
                stroke: new ol.style.Stroke({ color: '#c0392b', width: 2 }),
                radius: 6
            })
        })
    });
    map.addLayer(layer);
    mapConfig.layers.marker = layer;
}

function addCoordinatesControl() {
    map.addControl(new ol.control.MousePosition({
        coordinateFormat: function (coordinate) {
            return ol.coordinate.format(coordinate, 'Lat: {y}, Long: {x}', 5);
        },
        className: 'mouse_position_control ol-unselectable ol-control',
        projection: 'EPSG:4326',
        undefinedHTML: '&nbsp;'
    }));
}

/* ----------------------
   GEOMETRY CONTROL (Çizim tipi seçici)
   ---------------------- */

function addGeometryControl() {
    var geometryBtn = document.createElement('button');
    geometryBtn.textContent = "";
    geometryBtn.className = 'geometry_btn';
    geometryBtn.title = 'Geometri Tipi';

    var geometryTypeList = document.createElement('ul');

    ['Point', 'LineString', 'Polygon'].forEach(type => {
        var li = document.createElement('li');
        li.textContent = type;
        li.dataset.type = type;
        li.onclick = function () {
            startDrawing(type);
        };
        geometryTypeList.appendChild(li);
    });

    var container = document.createElement('div');
    container.className = 'geometry_control ol-control ol-unselectable';
    container.appendChild(geometryBtn);
    container.appendChild(geometryTypeList);

    map.addControl(new ol.control.Control({ element: container }));
}

/* ----------------------
   DRAW (çizim başlat/kapat)
   ---------------------- */

var activeDraw = null;

function startDrawing(type) {
    if (!mapConfig.layers.draw) {
        addDrawLayer();
    }

    // eğer daha önce aktif çizim varsa kaldır
    if (activeDraw) {
        map.removeInteraction(activeDraw);
        activeDraw = null;
    }

    activeDraw = new ol.interaction.Draw({
        source: mapConfig.layers.draw.getSource(),
        type: type
    });

    map.addInteraction(activeDraw);

    activeDraw.on("drawend", function (event) {
        // Yeni kayıt modalı boş gelsin:
        document.getElementById('featureId').value = "";
        document.getElementById('featureName').value = "";
        document.getElementById('saveFeatureBtn').textContent = "Kaydet";

        let geom = event.feature.getGeometry();
        let coords;

        if (type === "Point") {
            coords = [ol.proj.toLonLat(geom.getCoordinates())];
        } else if (type === "LineString") {
            coords = geom.getCoordinates().map(c => ol.proj.toLonLat(c));
        } else if (type === "Polygon") {
            coords = geom.getCoordinates()[0].map(c => ol.proj.toLonLat(c));
        }

        document.getElementById("featureType").value = type;
        document.getElementById("featureCoords").value = JSON.stringify(coords);

        // Modal aç (yeni kayıt modu)
        openModalForCreate();

        // Çizim bittiğinde draw mod kapansın (kullanıcı tekrar çizim başlatana kadar)
        map.removeInteraction(activeDraw);
        activeDraw = null;
    });
}

/* ----------------------
   Modal helper: create / edit
   ---------------------- */

function openModalForCreate() {
    // title, butonlar, alanlar
    var modalEl = document.getElementById('featureModal');
    if (!modalEl) return;
    // Başlık
    var title = modalEl.querySelector('.modal-title');
    if (title) title.textContent = "Yeni Konum Kaydet";

    // alanları temizle (isim boş)
    document.getElementById('featureId').value = "";
    document.getElementById('featureName').value = "";

    // save button text
    var saveBtn = document.getElementById('saveFeatureBtn');
    if (saveBtn) saveBtn.textContent = "Kaydet";

    // delete button gizle (varsa)
    var delBtn = document.getElementById('deleteFeatureBtn');
    if (delBtn) delBtn.style.display = "none";

    // show modal
    var modal = new bootstrap.Modal(modalEl);
    modal.show();
}

function openModalForEdit(id, name, type, coords) {
    var modalEl = document.getElementById('featureModal');
    if (!modalEl) return;
    // Başlık
    var title = modalEl.querySelector('.modal-title');
    if (title) title.textContent = "Konumu Güncelle";

    // set fields
    document.getElementById('featureId').value = id || "";
    document.getElementById('featureName').value = name || "";
    document.getElementById('featureType').value = type || "Point";
    document.getElementById('featureCoords').value = JSON.stringify(coords || []);

    // save button text
    var saveBtn = document.getElementById('saveFeatureBtn');
    if (saveBtn) saveBtn.textContent = "Güncelle";

    // delete button göster (varsa)
    var delBtn = document.getElementById('deleteFeatureBtn');
    if (delBtn) delBtn.style.display = "inline-block";

    var modal = new bootstrap.Modal(modalEl);
    modal.show();
}

/* ----------------------
   KAYDET / GÜNCELLE butonu
   ---------------------- */

var saveBtnEl = document.getElementById("saveFeatureBtn");
if (saveBtnEl) {
    saveBtnEl.addEventListener("click", async function () {
        const idVal = document.getElementById('featureId').value;
        const dto = {
            name: document.getElementById("featureName").value || "",
            featureType: document.getElementById("featureType").value || "Point",
            coordinates: JSON.parse(document.getElementById("featureCoords").value || "[]")
        };

        let url, payload;
        if (idVal && idVal.trim() !== "") {
            // güncelle
            url = '/Map/UpdateFeature';
            payload = Object.assign({ id: parseInt(idVal) }, dto);
        } else {
            // yeni kayıt
            url = '/Map/SaveFeature';
            payload = dto;
        }

        try {
            const resp = await fetch(url, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(payload)
            });
            const json = await resp.json();
            if (json && json.success) {
                // modal kapat ve haritayı yenile
                try {
                    var modalInstance = bootstrap.Modal.getInstance(document.getElementById("featureModal"));
                    if (modalInstance) modalInstance.hide();
                } catch (e) { /* ignore */ }

                document.getElementById('featureId').value = '';
                // Yeniden yükle
                loadFeatures();
            } else {
                alert("Sunucudan beklenen yanıt gelmedi.");
            }
        } catch (err) {
            console.error(err);
            alert("Kaydetme sırasında hata oluştu.");
        }
    });
}

/* ----------------------
   DELETE butonu (modal içinde)
   ---------------------- */
document.getElementById("deleteFeatureBtn").addEventListener("click", function () {

    const id = document.getElementById("featureId").value;

    console.log("Gönderilen ID:", id);

    if (!id || id === "0") {
        alert("ID bulunamadı!");
        return;
    }

    fetch('/Map/DeleteFeature', {
        method: 'POST',
        headers: {
            "Content-Type": "application/x-www-form-urlencoded"
        },
        body: "id=" + id
    })
    .then(response => response.json())
    .then(result => {
        if (result.success) {
            alert("Kayıt silindi.");
            location.reload();
        } else {
            alert("Silinemedi! Backend 'success: false' döndü.");
        }
    });
});


/* ----------------------
   Load features (DB'den çek ve haritaya ekle)
   ---------------------- */

function clearMapFeatures() {
    if (mapConfig.layers.marker) mapConfig.layers.marker.getSource().clear();
    if (mapConfig.layers.draw) mapConfig.layers.draw.getSource().clear();
}

function loadFeatures() {
    fetch('/Map/GetFeatures')
        .then(r => r.json())
        .then(items => {
            clearMapFeatures();
            if (!items || !items.length) return;

            // ensure marker + draw layers exist
            addMarkerLayer();
            if (!mapConfig.layers.draw) addDrawLayer();

            var markerSrc = mapConfig.layers.marker.getSource();
            var drawSrc = mapConfig.layers.draw.getSource();

            items.forEach(function (it) {
                var coords = [];
                try { coords = JSON.parse(it.coordinates || it.Coordinates || "[]"); } catch (e) { coords = []; }
                var type = it.featureType || it.FeatureType;
                var id = it.id || it.Id;
                var name = it.name || it.Name || "";

                if (!type || !coords) return;

                if (type === 'Point' && coords.length > 0) {
                    var p = ol.proj.fromLonLat([coords[0][0], coords[0][1]]);
                    var f = new ol.Feature({ geometry: new ol.geom.Point(p) });
                    f.set('id', id); f.set('name', name); f.set('type', 'Point');
                    markerSrc.addFeature(f);
                } else if (type === 'LineString' && coords.length > 0) {
                    var line = coords.map(function (c) { return ol.proj.fromLonLat([c[0], c[1]]); });
                    var f2 = new ol.Feature({ geometry: new ol.geom.LineString(line) });
                    f2.set('id', id); f2.set('name', name); f2.set('type', 'LineString');
                    drawSrc.addFeature(f2);
                } else if (type === 'Polygon' && coords.length > 0) {
                    var ring = coords.map(function (c) { return ol.proj.fromLonLat([c[0], c[1]]); });
                    var f3 = new ol.Feature({ geometry: new ol.geom.Polygon([ring]) });
                    f3.set('id', id); f3.set('name', name); f3.set('type', 'Polygon');
                    drawSrc.addFeature(f3);
                }
            });

        }).catch(e => {
            console.error("loadFeatures error:", e);
        });
}

/* ----------------------
   Düzenleme (modify) etkinleştirme
   ---------------------- */

function enableEditing() {
    // Modify for draw layer
    if (mapConfig.layers.draw) {
        var modifyDraw = new ol.interaction.Modify({ source: mapConfig.layers.draw.getSource() });
        map.addInteraction(modifyDraw);
        modifyDraw.on('modifyend', function (evt) {
            var f0 = null;
            evt.features.forEach(function (f) { if (!f0) f0 = f; });
            if (!f0) return;
            var geom = f0.getGeometry();
            var type;
            if (geom instanceof ol.geom.Point) type = 'Point';
            else if (geom instanceof ol.geom.LineString) type = 'LineString';
            else if (geom instanceof ol.geom.Polygon) type = 'Polygon';

            var coords = [];
            if (type === 'Point') {
                var p = ol.proj.toLonLat(geom.getCoordinates());
                coords = [[p[0], p[1]]];
            } else if (type === 'LineString') {
                coords = geom.getCoordinates().map(function (c) { var ll = ol.proj.toLonLat(c); return [ll[0], ll[1]]; });
            } else if (type === 'Polygon') {
                coords = geom.getCoordinates()[0].map(function (c) { var ll = ol.proj.toLonLat(c); return [ll[0], ll[1]]; });
            }

            var id = f0.get('id') || '';
            var name = f0.get('name') || '';

            // Fill modal with edited values and show "Güncelle"
            openModalForEdit(id, name, type, coords);
        });
    }

    // Modify for marker layer (points)
    if (mapConfig.layers.marker) {
        var modifyMarker = new ol.interaction.Modify({ source: mapConfig.layers.marker.getSource() });
        map.addInteraction(modifyMarker);
        modifyMarker.on('modifyend', function (evt) {
            var f0 = null;
            evt.features.forEach(function (f) { if (!f0) f0 = f; });
            if (!f0) return;
            var geom = f0.getGeometry();
            var p = ol.proj.toLonLat(geom.getCoordinates());
            var coords = [[p[0], p[1]]];
            var id = f0.get('id') || '';
            var name = f0.get('name') || '';
            openModalForEdit(id, name, 'Point', coords);
        });
    }
}

/* ----------------------
   Search setup (Zaten vardın, korunuyor)
   ---------------------- */

function setupSearch() {
    var btn = document.getElementById('btnSearch');
    if (!btn) return;
    btn.addEventListener('click', async function () {
        var qInput = document.getElementById('txtAddress');
        var q = qInput ? qInput.value.trim() : '';
        if (!q) return;
        try {
            var resp = await fetch('/Map/Search?q=' + encodeURIComponent(q), { headers: { 'Accept': 'application/json' } });
            var data = await resp.json();
            if (data && data.length > 0) {
                var lat = parseFloat(data[0].lat);
                var lon = parseFloat(data[0].lon);
                var center = ol.proj.fromLonLat([lon, lat]);
                map.getView().animate({ center: center, zoom: 14, duration: 800 });
                addMarkerLayer();
                var src = mapConfig.layers.marker.getSource();
                src.clear();
                src.addFeature(new ol.Feature({ geometry: new ol.geom.Point(center) }));
            } else {
                var info = document.getElementById('info');
                if (info) info.textContent = 'Adres bulunamadı';
            }
        } catch (e) {
            var infoErr = document.getElementById('info');
            if (infoErr) infoErr.textContent = 'Arama sırasında hata';
        }
    });
}

