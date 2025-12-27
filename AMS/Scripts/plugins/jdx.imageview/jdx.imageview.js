/*!
*** AUTHOR
    Bikram Shakya
    
*** BUILD DATE
    15/12/2015
*/

jQuery.fn.extend({

	imageView: function (option) {

		var defaults = {
			scaleFactor: 2,
			limitFactor: 20,
			modelView: { imgUrl: "", width: "", height: "", title: "" },
			zoomWithinFrame: false,
			zoomButton: true
		};
		var options = $.extend(defaults, option);

		var me = $(this);
		var canvasModel,canvasFrame;

		var canvas;
		var zoomPlus, zoomMinus, reset;

		var increment = 1;
		//var options.scaleFactor = 2;


		var dragData = null;
		var startPan = false;
		var imgLeft = 0;
		var imgTop = 0;
		var iLeft = 0;
		var iTop = 0;

		var defaultScale;

		var originX;
		var originY;


		function ResetZoom() {
			increment = 1;

			//var fullwidth = canvas.width() * defaultScale * increment;
			//var fullheight = canvas.height() * defaultScale * increment;

			imgLeft = iLeft; // originX - fullwidth / 2;
			imgTop = iTop; //originY - fullheight / 2;
		}


		if (options.modelView.imgUrl != "") {
			me.css({ cursor: 'pointer' });

			canvasModel = $('#imgCanvasModel');
			if (canvasModel.attr('id') == null || canvasModel.attr('id') == undefined) {
				canvasModel = $('<div id="imgCanvasModel" style="width:100%;height:100%;position:absolute;top:0;left:0;background-color:rgba(0,0,0,1);z-index:9999;display:none;"></div>').appendTo($('body'));

				var closebtn = $('<div class="btnClose-round"></div>');
				canvasModel.append(closebtn);

				$(closebtn).click(function () {
					closeFullscreen();
				});

			}




			me.click(function () {

				canvasModel.show();
				openFullscreen(canvasModel[0]);
				canvas = $('<img style="position:absolute;opacity:0"/>')
					.attr('id', 'canvasImg')
					.attr('src', options.modelView.imgUrl)
					.on('load', function () {
						var w = this.width;
						var h = this.height;

						if (h >= $(window).height()) {
							$(this).css({
								'width': 'auto',
								'height': '100%',
								'left': '50%',
								'transform': 'translateX(-50%)'
							});
						}
						else {
							$(this).css({
								'width': '100%',
								'height': 'auto',
								'top': '50%',
								'transform': 'translateY(-50%)'
							});
						}

						canvasModel.append($(this));

						setTimeout(function () {
							defaultScale = canvas.width() / w;

							originX = canvasModel.width() / 2;
							originY = canvasModel.height() / 2;

							iLeft = originX - canvas.width() / 2;
							iTop = originY - canvas.height() / 2;

							imgLeft = iLeft;
							imgTop = iTop;

							canvasTransform(imgLeft, imgTop, increment, defaultScale);

						}, 300);


					});

				canvas.mousedown(function (ev) {
					startDrag(ev);
				});
				canvas.mousemove(function (ev) {
					drag(ev);

				});

				canvas.mouseup(function (ev) {
					stopDrag(ev);

				});

				$('.zoomPlus').remove();
				$('.zoomReset').remove();
				$('.zoomMinus').remove();
				zoomPlus = $('<div class="zoomPlus" style="z-index:9999"></div>').appendTo(canvasModel);
				zoomReset = $('<div class="zoomReset" style="z-index:9999"></div>').appendTo(canvasModel);
				zoomMinus = $('<div class="zoomMinus" style="z-index:9999"></div>').appendTo(canvasModel);

				//zoomPlus
				zoomPlus.click(function () {
					if (increment >= options.limitFactor) return;
					increment *= options.scaleFactor;
					imgLeft = imgLeft * options.scaleFactor - originX;
					imgTop = imgTop * options.scaleFactor - originY;

					canvasTransform(imgLeft, imgTop, increment, defaultScale);
				});

				//ZoomMinus
				zoomMinus.click(function () {

					increment /= options.scaleFactor;
					imgLeft = (imgLeft + originX) / options.scaleFactor;
					imgTop = (imgTop + originY) / options.scaleFactor;

					//if (fullwidth - imgLeft <= canvas.width()) imgLeft = fullwidth - canvas.width();
					//if (fullheight - imgTop <= canvas.height()) imgTop = fullheight - canvas.height();

					if (increment < 1) {
						ResetZoom();
					}

					canvasTransform(imgLeft, imgTop, increment, defaultScale);

				});

				zoomReset.click(function () {
					ResetZoom();

					canvasTransform(imgLeft, imgTop, increment, defaultScale);

				});

				canvas.bind('mousewheel DOMMouseScroll', function (e) {
					var wheeloriginX, wheeloriginY;

					e.stopImmediatePropagation();
					e.stopPropagation();
					e.preventDefault();

					var delta = parseInt(e.originalEvent.wheelDelta || -e.originalEvent.detail);

					if (delta / 120 > 0) {
						e.originalEvent.preventDefault();

						if (increment >= options.limitFactor) return;

						wheeloriginX = e.clientX; //- canvas.offset().left;
						wheeloriginY = e.clientY; //- canvas.offset().top;


						var shiftfactor = 1;
						if (increment / options.scaleFactor >= 1) {
							shiftfactor = increment;
						}

						increment *= options.scaleFactor;

						imgLeft = 2 * imgLeft - wheeloriginX;
						imgTop = 2 * imgTop - wheeloriginY;

						canvasTransform(imgLeft, imgTop, increment, defaultScale);
					}
					else {
						e.originalEvent.preventDefault();

						wheeloriginX = e.clientX;// - canvas.offset().left;
						wheeloriginY = e.clientY;// - canvas.offset().top;

						increment /= options.scaleFactor;

						imgLeft = (imgLeft + wheeloriginX) / 2;
						imgTop = (imgTop + wheeloriginY) / 2;

						if (increment < 1) increment = 1;

						var fullwidth = canvas.width() * defaultScale * increment;
						var fullheight = canvas.height() * defaultScale * increment;

						//if (fullwidth - imgLeft <= canvasFrame.width()) imgLeft = fullwidth - canvasFrame.width();
						//if (fullheight - imgTop <= canvasFrame.height()) imgTop = fullheight - canvasFrame.height();

						if (imgLeft + fullwidth <= originX) imgLeft = originX * 2 - fullwidth;
						if (imgTop + fullheight <= originY * 2) imgTop = originY * 2 - fullheight;

						if (imgLeft > iLeft) imgLeft = iLeft;
						if (imgTop > iTop) imgTop = iTop;

						canvasTransform(imgLeft, imgTop, increment, defaultScale);

					}
				});


			});

		}
		

		function openFullscreen(elem) {
			if (elem.requestFullscreen) {
				elem.requestFullscreen();
			} else if (elem.webkitRequestFullscreen) { /* Safari */
				elem.webkitRequestFullscreen();
			} else if (elem.msRequestFullscreen) { /* IE11 */
				elem.msRequestFullscreen();
			}
		}

		function closeFullscreen() {
			if (document.exitFullscreen) {
				document.exitFullscreen();
			} else if (document.webkitExitFullscreen) { /* Safari */
				document.webkitExitFullscreen();
			} else if (document.msExitFullscreen) { /* IE11 */
				document.msExitFullscreen();
			}
			
		}

		document.addEventListener('fullscreenchange', exitHandler);
		document.addEventListener('webkitfullscreenchange', exitHandler);
		document.addEventListener('mozfullscreenchange', exitHandler);
		document.addEventListener('MSFullscreenChange', exitHandler);

		function exitHandler() {
			if (!document.fullscreenElement && !document.webkitIsFullScreen && !document.mozFullScreen && !document.msFullscreenElement) {
				///fire your event
				canvasModel.hide();

				if ($('#canvasImg').length > 0)
					$('img', canvasModel).remove();
				canvas = null;
			}
		} 

		

		function startDrag(ev) {
			ev.preventDefault();
			startPan = true;


			oldDrag = {
				x: imgLeft,
				y: imgTop
			};

			dragData = {
				x: ev.pageX,
				y: ev.pageY
			};

		}

		function drag(ev) {
			if (startPan) {
				ev.preventDefault();

				var dx = dragData.x - ev.pageX;
				var dy = dragData.y - ev.pageY;


				imgLeft = imgLeft - dx;
				imgTop = imgTop - dy;

				//if (imgLeft > originX) imgLeft = originX;
				//if (imgTop > iTop) imgTop = iTop;

				var fullwidth = canvas.width() * defaultScale * increment;
				var fullheight = canvas.height() * defaultScale * increment;

				//if (imgLeft + canvas.width() >= fullwidth) imgLeft = fullwidth - canvas.width();
				//if (imgTop + canvas.height() >= fullheight) imgTop = fullheight - canvas.height();

				if (imgLeft + fullwidth <= originX*2) imgLeft = originX * 2 - fullwidth;
				if (imgTop + fullheight <= originY * 2) imgTop = originY * 2 - fullheight;

				if (imgLeft > iLeft) imgLeft = iLeft;
				if (imgTop > iTop) imgTop = iTop;

				canvasTransform(imgLeft, imgTop, increment, defaultScale);

				dragData = {
					x: ev.pageX,
					y: ev.pageY
				};

			}
		}

		function stopDrag(ev) {
			startPan = false;
			dragData = null;
		}

		
		

		function canvasTransform(imgLeft, imgTop, increment, defaultScale) {
			canvas.css({
				width: '',
				height: '',
				left: '',
				top: '',
				opacity:'',
				'transform-origin': '0px 0px 0px', //imgLeft + 'px ' + imgTop + 'px 0px',
				//'backface-visibility': 'hidden',
				//perspective: '1000px',
				position: 'absolute',
				transform: 'translate(' + imgLeft + 'px,' + imgTop + 'px) scale(' + (increment * defaultScale) + ')',
				'transition': 'transform 600ms cubic-bezier(0.165, 0.840, 0.440, 1.000)'
			});
		}

	}

});//fn.extend