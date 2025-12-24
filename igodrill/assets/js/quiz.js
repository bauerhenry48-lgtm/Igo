//******************************************************************************
//
// 銀星囲碁ドリル クイズ
// 
// 最終更新日: 2015/05/25
//
//******************************************************************************

var g_question		= null;
var g_color = {
	"1"		: null,	// 自分
	"-1"	: null	// 相手
};
var g_maxXY	= 0;
var g_ofsX	= 0;
var g_ofsY	= 0;

//------------------------------------------------------------------------------
// クイズの配置
//------------------------------------------------------------------------------ 
// @param pos		座標(左上"000"～右下"400") 文字列なので注意
// @param color 	色("B" or "W")
//------------------------------------------------------------------------------
function createQuiz() {
	trace(g_ss.selectedIssue);
	trace(g_ss.selectedLevel);
	trace(g_ss.selectedQuiz);

	g_question = mst_quiz;
	trace(g_question);

	// 先手色
	if (g_question[Q_IDX_FIRST_COLOR] == 1) {
		g_color = {
			"1"		: "B",
			"-1"	: "W"
		};
	} else {
		g_color = {
			"1"		: "W",
			"-1"	: "B"
		};
	}

	// クイズヘッダーの作成
	createQuizHeader();
	
	// 盤面の作成
	createQuizBoard();


	// 問題文章
	$('#quiz_text_window_text').html(g_question[Q_IDX_DETAIL].replace(/@@/g,'<br>'));
	//$('#quiz_text_window_text').html('１２３４５６７８９０１２３４５６<br>２２３４５６７８９０１２３４５６<br>３２３４５６７８９０１２３４５６<br>４２３４５６７８９０１２３４５６<br>');

}

//------------------------------------------------------------------------------
// クイズヘッダーの配置
//------------------------------------------------------------------------------
function createQuizHeader() {

	var issueNoStr	= g_ss.selectedIssue;
	var lvStr		= g_ss.selectedLevel	+1;	// 値は０始まりだが、CSSクラス名は１始まり。
	var noStr		= g_ss.selectedQuiz		+1;
	var noStr1;
	var noStr0;
	var cateStr		= g_question[Q_IDX_CATEGORY];
	
	issueNoStr	= ('00' + issueNoStr).substr(-2);
	lvStr		= ('00' + lvStr).substr(-2);
	noStr		= ('00' + noStr).substr(-2);
	noStr1		= noStr.substr(0,1);
	noStr0		= noStr.substr(1,1);
	cateStr		= ('00' + cateStr).substr(-2);
	
	$('#quiz_header_issue').removeClass();
	$('#quiz_header_issue').addClass('vol' + issueNoStr);
	$('#quiz_header_lv').removeClass();
	$('#quiz_header_lv').addClass('lv' + lvStr);
	$('#quiz_header_num1, #quiz_header_num0').removeClass(function (index, css) {
		return (css.match(/\bnum\d+/g) || []).join(' ');
	});
	$('#quiz_header_num1').addClass('num' + noStr1);
	$('#quiz_header_num0').addClass('num' + noStr0);
	$('#quiz_header_cate').removeClass();
	$('#quiz_header_cate').addClass('cate' + cateStr);

	// クイズヘッダー手目の配置
	//setQuizHeaderTurn(g_color[g_target], g_turn);
	setQuizHeaderTurn(g_color[1], 0);
}

//------------------------------------------------------------------------------
// クイズヘッダー手目の配置
//------------------------------------------------------------------------------ 
// @param pos		座標(左上"000"～右下"400") 文字列なので注意
// @param color 	色("B" or "W")
//------------------------------------------------------------------------------
function setQuizHeaderTurn(color, no) {
	if (color == 'B') {
		$('#turn_color').html('黒番');
	} else {
		$('#turn_color').html('白番');
	}
	
	var noStr = ('00' + (no+1)).substr(-3);
	$('#turn_no').html(noStr);
}










//------------------------------------------------------------------------------
// クイズ盤面の配置
//------------------------------------------------------------------------------
function createQuizBoard() {
	// 盤面の作成
	createBoard(g_question[Q_IDX_BOARD_TYPE]);

	// 置き石[黒]
	for (var i=0; i < g_question[Q_IDX_FIRST_BLACK].length; i++) {
		putStone(g_question[Q_IDX_FIRST_BLACK][i], 'B');
	}
	// 置き石[白]
	for (var i=0; i < g_question[Q_IDX_FIRST_WHITE].length; i++) {
		putStone(g_question[Q_IDX_FIRST_WHITE][i], 'W');
	}
	// 置きマーク
	for (var i=0; i < g_question[Q_IDX_FIRST_MARK].length; i++) {
		var tmp = g_question[Q_IDX_FIRST_MARK][i].split(',');
		if (tmp.length < 2) continue;
		setMark(tmp[1], tmp[0]);
	}
}

//------------------------------------------------------------------------------
// 盤面の作成
//------------------------------------------------------------------------------ 
// @param type 1 = 19路盤, 2 ～ 5 = 13路盤
//------------------------------------------------------------------------------
function createBoard(type) {
	g_maxXY = 13;
	var bClass = '';
	if (type == 1) {
		g_maxXY = 19;
	} else if (type == 3) {
		g_ofsX = 6;
		bClass = 'rt';
	} else if (type == 4) {
		g_ofsX = 6;
		g_ofsY = 6;
		bClass = 'rb';
	} else if (type == 5) {
		g_ofsY = 6;
		bClass = 'lb';
	}
	
	/*
	var contents = '<table>';
	for (var y = 0; y < g_maxXY; y++) {
		contents += '<tr>';
		for (var x = 0; x < g_maxXY; x++) {
			// 0 でも 000 とする必要があるので
			// ('00' + p).substr(-3) のような対応を行っています
			contents += '<td id="cell-' + ('00' + ((y+g_ofsY) * 20 + (x+g_ofsX))).substr(-3) + '" class="cell"><div class="stone"></div></td>';
		}
		contents += '</tr>';
	}
	contents += '</table>';
	*/
	
	var contents = '';
	for (var y = 0; y < g_maxXY; y++) {
		contents += '<div class="board-row">';
		for (var x = 0; x < g_maxXY; x++) {
			// 0 でも 000 とする必要があるので
			// ("00" + p).substr(-3) のような対応を行っています
			contents += '<div id="cell-' + ('00' + ((y+g_ofsY) * 20 + (x+g_ofsX))).substr(-3) + '" class="cell"><div class="stone"></div></div>';
		}
		contents += "</div>";
	}	
	
	$('#board').removeClass('board19 board13 lt rt rb lb');
	if (g_maxXY == 19) {
		$('#board').addClass('board19');
	} else {
		$('#board').addClass('board13');
		if (bClass != '') {
			$('#board').addClass(bClass);
		}
	}
	
	//$('#board').append(contents);
	$('#board').html(contents);
}

//------------------------------------------------------------------------------
// 石の配置(座標番号)
//------------------------------------------------------------------------------ 
// @param pos		座標(左上"000"～右下"400") 文字列なので注意
// @param color 	色("B" or "W")
//------------------------------------------------------------------------------
function putStone(pos, color) {
	putStoneToObj($('#cell-' + pos), color);
}
//------------------------------------------------------------------------------
// 石の配置(jQueryオブジェクト)
//------------------------------------------------------------------------------ 
// @param obj		配置するjQueryオブジェクト
// @param color 	色("B" or "W")
//------------------------------------------------------------------------------
function putStoneToObj(jo, color) {
	var stoneObj = jo.children('.stone');
	
	stoneObj.removeClass('stoneW');
	stoneObj.removeClass('stoneB');
	
	stoneObj.addClass('stone' + color);
}

//------------------------------------------------------------------------------
// 石の除去(座標番号)
//------------------------------------------------------------------------------ 
// @param pos		座標(左上"000"～右下"400") 文字列なので注意
// @param color 	色("B" or "W")
//------------------------------------------------------------------------------
function removeStone(pos) {
	removeStoneToObj($('#cell-' + pos));
}
//------------------------------------------------------------------------------
// 石の除去(jQueryオブジェクト)
//------------------------------------------------------------------------------ 
// @param obj		配置するjQueryオブジェクト
// @param color 	色("B" or "W")
//------------------------------------------------------------------------------
function removeStoneToObj(jo) {
	var stoneObj = jo.children('.stone');
	
	stoneObj.removeClass('stoneW');
	stoneObj.removeClass('stoneB');
}

//------------------------------------------------------------------------------
// 石のクリア(座標番号)
//------------------------------------------------------------------------------ 
// @param pos		座標(左上"000"～右下"400") 文字列なので注意
//------------------------------------------------------------------------------
function clearStone(pos) {
	clearStoneToObj($('#cell-' + pos));
}
//------------------------------------------------------------------------------
// 石のクリア(jQueryオブジェクト)
//------------------------------------------------------------------------------ 
// @param obj		配置するjQueryオブジェクト
//------------------------------------------------------------------------------
function clearStoneToObj(jo) {
	var stoneObj = jo.children('.stone');
	
	stoneObj.removeClass('stoneW');
	stoneObj.removeClass('stoneB');
	stoneObj.text('');
	stoneObj.removeClass('mark');
}

//------------------------------------------------------------------------------
// 石の存在(座標番号)
//------------------------------------------------------------------------------ 
// @param pos		座標(左上"000"～右下"400") 文字列なので注意
//------------------------------------------------------------------------------
function existStone(pos) {
	return existStoneToObj($('#cell-' + pos));
}
//------------------------------------------------------------------------------
// 石の存在(jQueryオブジェクト)
//------------------------------------------------------------------------------ 
// @param obj		配置するjQueryオブジェクト
//------------------------------------------------------------------------------
function existStoneToObj(jo) {
	var stoneObj = jo.children(".stone");
	if (stoneObj.hasClass('stoneB') || stoneObj.hasClass('stoneW')) {
		return true;
	}
	return false;
}

//------------------------------------------------------------------------------
// 石状態の取得(座標)
//------------------------------------------------------------------------------ 
// @param pos		座標(左上"000"～右下"400") 文字列なので注意
//------------------------------------------------------------------------------
function getStoneState(pos) {
	return getStoneStateToObj($('#cell-' + pos));
}
//------------------------------------------------------------------------------
// 石状態の取得(jQueryオブジェクト)
//------------------------------------------------------------------------------ 
// @param obj		配置するjQueryオブジェクト
// @return string	[座標,マーク,数字]
//------------------------------------------------------------------------------
function getStoneStateToObj(jo) {
	var ret		= [];

	ret.push(jo.attr('id').replace('cell-', ''));

	var text	= jo.text();
	if (text != '') {
		var idx = array_search(text, markList);

		//if (jo.children('.stone').hasClass('.mark')) {
		if (idx != false) {
			// マークとみなす
			ret.push(idx);
			ret.push('');
		} else {
			// 数字とみなす
			ret.push('');
			ret.push(text);
		}
	}
	return ret;
}


//------------------------------------------------------------------------------
// 囲まれた石の除去
//------------------------------------------------------------------------------ 
// @param color 	色("B" or "W")
//------------------------------------------------------------------------------
function chechStoneRemove(color) {
	var ret = [];
	if (color == 'B') {
		ret = ret.concat(_chechStoneRemove('W'));
		ret = ret.concat(_chechStoneRemove('B'));
	} else if (color == 'W') {
		ret = ret.concat(_chechStoneRemove('B'));
		ret = ret.concat(_chechStoneRemove('W'));
	} else {
		ret = _chechStoneRemove(color);
	}
	return ret;
}
function _chechStoneRemove(color) {
	var ret = [];
	for (var y = 0; y < g_maxXY; y++) {
		for (var x = 0; x < g_maxXY; x++) {
			var no = (y+g_ofsY) * 20 + (x+g_ofsX);
			var jo = $('#cell-' + ('00' + no).substr(-3));
			if (color == '' || jo.children('.stone').hasClass('stone' + color)) {
				var list = [];
				list = checkStone(document, no, list);
				if (list !== false) {
					for (var i=0; i < list.length; i++) {
						var pos = ('00' + list[i]).substr(-3);
						ret.push(getStoneState(pos));
						//removeStone(pos);
						clearStone(pos);
					}
				}
			}
		}
	}
	return ret;
}

//------------------------------------------------------------------------------
// 禁じ手チェック
//------------------------------------------------------------------------------ 
// @param pos		座標(左上"000"～右下"400") 文字列なので注意
// @param color 	色("B" or "W")
//------------------------------------------------------------------------------
function chechStoneTaboo(pos, color) {

	// 仮想盤面を作成
	var tmpBoard = $('<div>' +  $('#board').html() + '</div>');
	
	// 仮に石を置いてみる
	var tmpStone = $('#cell-' + pos, tmpBoard);
	putStoneToObj(tmpStone, color);

	// 禁じ手かチェック
	if (color == 'B') {
		var numW = _chechStoneTaboo(tmpBoard, 'W').length;
		var numB = _chechStoneTaboo(tmpBoard, 'B').length;
		trace('B:' + numB);
		trace('W:' + numW);
		if (numW < numB) {
			// 相手を取れないのに自分が取られていたら禁じ手
			trace('禁じ手');
			return true;
		}
	} else if (color == 'W') {
		var numB = _chechStoneTaboo(tmpBoard, 'B').length;
		var numW = _chechStoneTaboo(tmpBoard, 'W').length;
		trace('B:' + numB);
		trace('W:' + numW);
		if (numB < numW) {
			// 相手を取れないのに自分が取られていたら禁じ手
			trace('禁じ手');
			return true;
		}
	}
	return false;
}
function _chechStoneTaboo(tmpBoard, color) {
	var ret = [];

	for (var y = 0; y < g_maxXY; y++) {
		for (var x = 0; x < g_maxXY; x++) {
			var no = (y+g_ofsY) * 20 + (x+g_ofsX);
			var jo = $('#cell-' + ('00' + no).substr(-3), tmpBoard);
			if (color == '' || jo.children('.stone').hasClass('stone' + color)) {
				var list = [];
				list = checkStone(tmpBoard, no, list);
				if (list !== false) {
					for (var i=0; i < list.length; i++) {
						var pos = ('00' + list[i]).substr(-3);
						var tmpStone = $('#cell-' + pos, tmpBoard);
						ret.push(getStoneStateToObj(tmpStone));
						clearStoneToObj(tmpStone);
					}
				}
			}
		}
	}
	return ret;
}

//------------------------------------------------------------------------------
// 囲まれた石のチェック
//------------------------------------------------------------------------------ 
// @param base	 	基準要素
// @param no		座標(左上"000"～右下"400") 数値なので注意
// @param list	 	チェック済リスト
//------------------------------------------------------------------------------
function checkStone(base, no, list) {

	if (array_search(no, list) !== false) {
		return list;
	}

	var jo0 = $('#cell-' + ('00' + no).substr(-3), base);
	var selfColor;
	var oppositeColor;
	if (jo0.children('.stone').hasClass('stoneB')) {
		selfColor		= 'stoneB';
		oppositeColor	= 'stoneW';
	} else if (jo0.children('.stone').hasClass('stoneW')) {
		selfColor		= 'stoneW';
		oppositeColor	= 'stoneB';
	} else {
		return false;
	}

	list.push(no);

	
	var id1	= no - 20;
	var id2	= no + 20;
	var id3	= no - 1;
	var id4	= no + 1;

	var jo1 = $('#cell-' + ('00' + id1).substr(-3), base);
	var jo2 = $('#cell-' + ('00' + id2).substr(-3), base);
	var jo3 = $('#cell-' + ('00' + id3).substr(-3), base);
	var jo4 = $('#cell-' + ('00' + id4).substr(-3), base);


	if (jo1.length == 0 || jo1.children('.stone').hasClass(oppositeColor)) {
		// 相手
	} else if (jo1.children('.stone').hasClass(selfColor)) {
		// 自分
		list = checkStone(base, id1, list);
		if (list == false) {
			return false;
		}
	} else {
		// 空白
		return false;
	}

	if (jo2.length == 0 || jo2.children('.stone').hasClass(oppositeColor)) {
		// 相手
	} else if (jo2.children('.stone').hasClass(selfColor)) {
		// 自分
		list = checkStone(base, id2, list);
		if (list == false) {
			return false;
		}
	} else {
		// 空白
		return false;
	}

	if (jo3.length == 0 || jo3.children('.stone').hasClass(oppositeColor)) {
		// 相手
	} else if (jo3.children('.stone').hasClass(selfColor)) {
		// 自分
		list = checkStone(base, id3, list);
		if (list == false) {
			return false;
		}
	} else {
		// 空白
		return false;
	}

	if (jo4.length == 0 || jo4.children('.stone').hasClass(oppositeColor)) {
		// 相手
	} else if (jo4.children('.stone').hasClass(selfColor)) {
		// 自分
		list = checkStone(base, id4, list);
		if (list == false) {
			return false;
		}
	} else {
		// 空白
		return false;
	}

	return list;
}



//------------------------------------------------------------------------------
// 数字の配置(座標)
// ※数字とマークはどちらか一方しか配置できません
//------------------------------------------------------------------------------ 
// @param pos		座標(左上"000"～右下"400") 文字列なので注意
// @param n 		０～９
//------------------------------------------------------------------------------
function setNumber(pos, n) {
	setNumberToObj($('#cell-' + pos), n);
}
//------------------------------------------------------------------------------
// 数字の配置(jQueryオブジェクト)
//------------------------------------------------------------------------------ 
// @param obj		配置するjQueryオブジェクト
// @param n 		０～９
//------------------------------------------------------------------------------
function setNumberToObj(jo, n) {
	var stoneObj = jo.children('.stone');
	stoneObj.text(n);	
	stoneObj.removeClass('mark');
}

//------------------------------------------------------------------------------
// 数字の除去(座標)
//------------------------------------------------------------------------------ 
// @param pos		座標(左上"000"～右下"400") 文字列なので注意
//------------------------------------------------------------------------------
function unsetNumber(pos) {
	unsetNumberToObj($('#cell-' + pos), n);
}
//------------------------------------------------------------------------------
// 数字の除去(jQueryオブジェクト)
//------------------------------------------------------------------------------ 
// @param obj		配置するjQueryオブジェクト
//------------------------------------------------------------------------------
function unsetNumberToObj(jo) {
	var stoneObj = jo.children('.stone');
	stoneObj.text('');	
}


//------------------------------------------------------------------------------
// マークの配置(座標)
// ※数字とマークはどちらか一方しか配置できません
//------------------------------------------------------------------------------ 
// @param pos		座標(左上"000"～右下"400") 文字列なので注意
// @param type 		GFSおよびGF5の仕様内の数字３桁
//------------------------------------------------------------------------------
function setMark(pos, type) {
	var stoneObj = $('#cell-' + pos).children('.stone');
	stoneObj.text(markList[type]);
	stoneObj.addClass('mark');
}

//------------------------------------------------------------------------------
// マークの除去(座標)
// ※数字とマークはどちらか一方しか配置できません
//------------------------------------------------------------------------------ 
// @param pos		座標(左上"000"～右下"400") 文字列なので注意
//------------------------------------------------------------------------------
function unsetMark(pos) {
	var stoneObj = $('#cell-' + pos).children('.stone');
	stoneObj.text('');
	stoneObj.removeClass('mark');
}

//------------------------------------------------------------------------------
// マークの取得(座標)
//------------------------------------------------------------------------------ 
// @param pos		座標(左上"000"～右下"400") 文字列なので注意
//------------------------------------------------------------------------------
function getMark(pos) {
	return getMarkToObj($('#cell-' + pos));
}
//------------------------------------------------------------------------------
// マークの取得(jQueryオブジェクト)
//------------------------------------------------------------------------------ 
// @param obj		配置するjQueryオブジェクト
//------------------------------------------------------------------------------
function getMarkToObj(jo) {
	var stoneObj = jo.children('.stone');
	
	var idx = array_search(stoneObj.text(), markList);
	if (idx != false) {
		return idx;
	}
	return false;
}


var markList = {
	"500": "Ａ",
	"501": "Ｂ",
	"502": "Ｃ",
	"503": "Ｄ",
	"504": "Ｅ",
	"505": "Ｆ",
	"506": "Ｇ",
	"600": "あ",
	"601": "い",
	"602": "う",
	"603": "え",
	"604": "お",
	"700": "▲",
	"701": "■",
	"702": "×",
	"703": "←",
	"704": "→",
	"705": "↑",
	"706": "↓",
}

