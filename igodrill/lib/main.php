<?php

// 必要ファイルのインクルード
include_once("config.php");
include_once("fnc.php");

// セッション処理開始
session_start();

// モードの取得
// (a1, b1 といった画面識別子を取得)
$mode	= getMode();

// --------------------
// ログ出力
// --------------------
$ary_log = array();
$fname = LOG_DIR . $mode.'.log';
//debugLog($fname);
$ary_log[]	= $mode;
//debugLog($fname, $ary_log);

$issue_id	= null;
$level_id	= null;
$quiz_idx	= null;

if (isset($_POST['issue_id'])) {
	$issue_id	= $_POST['issue_id'];
	setSession('issue_id', $issue_id);
}
else if ($mode == PAGE_C1 || $mode == PAGE_C2 || $mode == PAGE_D1 || $mode == PAGE_D2) {
	header('Location: ./index.php');
}

if (isset($_POST['level_id'])) {
	$level_id	= $_POST['level_id'] + 1;
	setSession('level_id', $level_id - 1);
}
else if ($mode == PAGE_C2 || $mode == PAGE_D1 || $mode == PAGE_D2) {
	header('Location: ./index.php');
}

if (isset($_POST['quiz_id'])) {
	$quiz_idx	= $_POST['quiz_id'];
	setSession('quiz_id', $quiz_idx);
}
else if ($mode == PAGE_D1 || $mode == PAGE_D2) {
	header('Location: ./index.php');
}


$mst_user_backnumber_list	= array();

$mst_latestOpenID			= '';
$mst_issue_list				= array();
$mst_level_list				= array();
$mst_drill_list				= array();
$mst_quiz					= array();


// ------------------------------------------------------------------
// 有効な号リストと最新号IDを取得
// ------------------------------------------------------------------

// 有効な号リストを取得
$issue_data = @file_get_contents(FNAME_PUBLISH_DATA);
if ($issue_data !== FALSE) {
	// フォーマット。
	//	OpenID, 公開日付
	//	201501,2015/01/01
	//	201502,2015/02/01

	$is_debug_time = false;
	if (is_file(FNAME_DEBUG_NOW_TIME) && ($now = @file_get_contents(FNAME_DEBUG_NOW_TIME)) != FALSE && strtotime($now) !== FALSE) {
		$is_debug_time = true;
		$now	= strtotime($now);
	} else {
		$now	= time();
	}
	$max_issue_num	= 6;
	$tmp_mst_issue_list = array();
	
	$issue_data = cnvCRLF($issue_data);
	$ary_issue	= explode("\r\n", $issue_data);
	foreach($ary_issue as $v) {
		if ($v == '') continue;
		$data	= explode(',', $v);
		
		$OpenID	= $data[0];
		$s_date	= $data[1];
		// デバッグの場合は、６カ月制限廃止
		if (strtotime($s_date) <= $now && ($is_debug_time || strtotime($s_date . ' + 6 month') >= $now)) {
			$tmp_mst_issue_list[$OpenID]	= $s_date;
		}
	}

	// 公開日付順に並び変え
	asort($tmp_mst_issue_list);
	foreach($tmp_mst_issue_list as $k => $v) {
		$mst_issue_list[] = strVal($k);
		// 個数制限は廃止。バックナンバー表示数は発行日付で制御。
		//if (count($mst_issue_list) >= $max_issue_num) break;
	}
}

// 最新号IDを取得
$c	= count($mst_issue_list);
if ($c > 0) {
	$mst_latestOpenID	= $mst_issue_list[$c-1];
}


if ($mode == PAGE_A1) {
	// ------------------------------------------------------------------
	// ユーザーのアクセスを記録
	// ------------------------------------------------------------------

	$ary_log[]	= $mode;
	//debugLog($fname, $ary_log);
}

// ------------------------------------------------------------------
// ユーザーのバックナンバーを取得
// ------------------------------------------------------------------
if (is_file(FNAME_DEBUG_USER_BACKNUMBER) && ($debug_yearmonth = @file_get_contents(FNAME_DEBUG_USER_BACKNUMBER)) != FALSE && $debug_yearmonth != '') {
	// フォーマット
	//	OpenID＜改行CRLF区切り＞
	//	201501
	//	201502
	//	201503
	$debug_yearmonth = cnvCRLF($debug_yearmonth);
	foreach(explode("\r\n", $debug_yearmonth) as $v) {
		if ($v == '') continue;
		$mst_user_backnumber_list[]	= $v;
	}
}
else if (isset($_COOKIE['yearmonth'])) {
	foreach(explode(',', $_COOKIE['yearmonth']) as $v) {
		if ($v == '') continue;
		$mst_user_backnumber_list[]	= $v;
	}
}

// ------------------------------------------------------------------
// 問題データを取得
// ------------------------------------------------------------------
if ($mode == PAGE_C1 || $mode == PAGE_C2 || $mode == PAGE_D1 || $mode == PAGE_D2) {
	if ($issue_id != null) {
		$drill_data = @file_get_contents(sprintf(FNAME_VOL_DATA, $issue_id));
		if ($drill_data !== FALSE) {
			// フォーマット。
			//	OpenID,難易度,カテゴリ1,問題範囲,カテゴリ2,問題範囲, ...
			//	201501,1,1,1-5,2,1-15,3,1-5,4,1-5
			//	201501,2,1,1-5,2,1-15,3,1-5,5,1-5
			
			$drill_data = cnvCRLF($drill_data);
			$ary_drill	= explode("\r\n", $drill_data);
			foreach($ary_drill as $v) {
				if ($v == '') continue;
				$data	= explode(',', $v);

				$OpenID	= $data[0];
				$level	= $data[1];
				for ($j=2; $j < count($data); $j += 2) {
					$cate_id	= $data[$j + 0];
					$range		= $data[$j + 1];
					$tmp	= explode('-', $range);
					$start	= $tmp[0];
					$end	= (count($tmp)>1)?$tmp[1]:$tmp[0];

					if (!isset($mst_level_list[$level-1])) {
						$mst_level_list[$level-1]	= 0;
					}
					$mst_level_list[$level-1]		+= $end - $start + 1;
				}
			}
		}
	}
}

if ($mode == PAGE_C2 || $mode == PAGE_D1 || $mode == PAGE_D2) {

	if ($issue_id != null && $level_id != null) {
		$drill_data = @file_get_contents(sprintf(FNAME_VOL_DATA, $issue_id));
		if ($drill_data !== FALSE) {
			// フォーマット。
			//	OpenID,難易度,カテゴリ1,問題範囲,カテゴリ2,問題範囲, ...
			//	201501,1,1,1-5,2,1-15,3,1-5,4,1-5
			//	201501,2,1,1-5,2,1-15,3,1-5,5,1-5
			$idx	= 0;
			
			$drill_data = cnvCRLF($drill_data);
			$ary_drill	= explode("\r\n", $drill_data);
			foreach($ary_drill as $v) {
				if ($v == '') continue;
				$data	= explode(',', $v);

				$OpenID	= $data[0];
				$level	= $data[1];
				
				if ($level != $level_id) continue;
				
				for ($j=2; $j < count($data); $j += 2) {
					$cate_id	= $data[$j + 0];
					$range		= $data[$j + 1];
					$tmp	= explode('-', $range);
					$start	= $tmp[0];
					$end	= (count($tmp)>1)?$tmp[1]:$tmp[0];
					
					for ($l = $start; $l <= $end; $l++) {
						$mst_drill_list[$idx]	= convertQuestion($level_id, $cate_id, $l, $mode, $idx, $quiz_idx, $ary_log);
						$idx++;
					}
				}
			}
		}

		if ($quiz_idx != null) {
			$mst_quiz	= $mst_drill_list[$quiz_idx];
			$tmp = $mst_drill_list[$quiz_idx];
			foreach($tmp as $k => $v) {
				if ($k == Q_IDX_CATEGORY) continue;
				unset($mst_drill_list[$quiz_idx][$k]);
			}
		}
	}
}

$content_fname	= sprintf("%s/%s.html", HTML_BASE_DIR, $mode);

$contents	= @file_get_contents($content_fname);

if ($contents !== FALSE) {
	$server_data	= '';
	$server_data	.= '<script>';
	$server_data	.= 'var AU_URL = "' 				. AU_URL . '";';
	$server_data	.= 'var SERIAL_URL = "' 			. SERIAL_URL . '";';
	$server_data	.= 'var CAMPAIGN_URL = "' 			. CAMPAIGN_URL . '";';
	$server_data	.= 'var mst_latestOpenID = "' 		. $mst_latestOpenID . '";';
	$server_data	.= 'var mst_user_backnumber_list = ' . json_encode($mst_user_backnumber_list, TRUE) . ';';
	$server_data	.= 'var mst_issue_list = ' 			. json_encode($mst_issue_list, TRUE) . ';';
	$server_data	.= 'var mst_level_list = ' 			. json_encode($mst_level_list, TRUE) . ';';
	$server_data	.= 'var mst_drill_list = ' 			. json_encode($mst_drill_list, TRUE) . ';';
	$server_data	.= 'var mst_quiz = ' 				. json_encode($mst_quiz, TRUE) . ';';
	$server_data	.= 'var user_issue = "' 			. getSession('issue_id', '') . '";';
	$server_data	.= 'var user_level = ' 				. getSession('level_id', 'null') . ';';
	$server_data	.= 'var user_quiz = ' 				. getSession('quiz_id', 'null') . ';';
	$server_data	.= '</script>';

	// 少なくとも「HTL21（Android 4.1.1）」で、
	// 「bfCache」が無効になる程ブラウザバックした時に、
	// サーバへPOSTパラメータを伴った再通信が発生するようなのだが、
	// 何故かその際は、.js や .css の外部ファイルが評価されないため、
	// 手動で、自分から再度、POST通信を行う。
	$server_data	.= '<script>';
	$server_data	.= 'function init(event) {';
	$server_data	.= '	if (!event.persisted && (typeof INIT_FG) == "undefined") {';
	//$server_data	.= '		window.location.reload(true);';
	$server_data	.= '		document.getElementById("server_form").submit();';
	$server_data	.= '	}';
	$server_data	.= '}';
	$server_data	.= '</script>';
	$server_data2	= '';
	$server_data2	.= '<form id="server_form" style="display:none;" method="POST">';
	$server_data2	.= '<input type="hidden" name="issue_id" value="' . getSession('issue_id', '') . '">';
	$server_data2	.= '<input type="hidden" name="level_id" value="' . getSession('level_id', 'null') . '">';
	$server_data2	.= '<input type="hidden" name="quiz_id" value="' . getSession('quiz_id', 'null') . '">';
	$server_data2	.= '</form>';

	$contents	= str_replace(HTML_REPLACE_STR, $server_data, $contents);
	$contents	= str_replace('<link rel="apple-touch-icon-precomposed" href="./', '<link rel="apple-touch-icon-precomposed" href="./assets/', $contents);
	$contents	= str_replace('<link rel="stylesheet" href="./', '<link rel="stylesheet" href="./assets/', $contents);
	//$contents	= str_replace('<script src="./', '<script src="./assets/', $contents);
	//$contents	= str_replace('<img src="./', '<img src="./assets/', $contents);
	$contents	= str_replace(' src="./', ' src="./assets/', $contents);

	$contents	= str_replace('<a href="serial.html"></a>', '<a href="' . SERIAL_URL . '"></a>', $contents);
	$contents	= str_replace('<a href="campaign.html"></a>', '<a href="' . CAMPAIGN_URL . '"></a>', $contents);
	$contents	= str_replace('<a href="au.html"></a>', '<a href="' . AU_URL . '"></a>', $contents);

	$contents	= str_replace('<body>', '<body onpageshow="init(event)">', $contents);
	$contents	= str_replace('</body>', $server_data2.'</body>', $contents);

	// デバッグ用
	//$contents	= preg_replace('@\?\d+">@', '?'.time().'">', $contents);
	//$contents	= preg_replace('@\?\d+" />@', '?'.time().'" />', $contents);
	//$ary_log[]	= $contents;
}
//header("Cache-Control: no-store, no-cache");
//header("Pragma: no-store, no-cache");
//header("Expires: -1");
echo $contents;

debugLog($fname, $ary_log);

// --------------------------------------------------------------------------------
// 起動モードの取得
// http://xxxx.com/xxxxx/a3.php から 「a3」 のみを取得する
// --------------------------------------------------------------------------------
function getMode() {
	$ret	= str_replace(BASE_DIR, '', $_SERVER['SCRIPT_FILENAME']);
	$ret	= substr($ret, 0, strrpos($ret, '.'));

	$tbl_url2mode = array(
		'au'			=> PAGE_AU,
		'index'			=> PAGE_A1,
		'backnumber'	=> PAGE_B1,
		'level'			=> PAGE_C1,
		'drill'			=> PAGE_C2,
		'quiz'			=> PAGE_D1,
		'game'			=> PAGE_D2,
		'help'			=> PAGE_E1,
		'serial'		=> PAGE_F1,
		'campaign'		=> PAGE_CAMPAIGN,
	);
	if (array_key_exists($ret, $tbl_url2mode)) {
		$ret = $tbl_url2mode[$ret];
	}
	return $ret;
}

// --------------------------------------------------------------------------------
// 問題データ変換
// --------------------------------------------------------------------------------
function convertQuestion($level_id, $cate_id, $no, $mode, $idx, $quiz_idx, &$ary_log) {
	$tbl_level_dir	= array('1_syokyu', '2_tyukyu', '3_jyoukyu', '4_yuudan1', '5_yuudan2', '6_koudan');
	$tbl_cate_dir	= array('1_fuseki', '2_tume', '3_tesuzi', '4_yose', '5_semeai');

	$ary_log[]	= "convertQuestion($level_id, $cate_id, $no, $quiz_idx)";

	$path	= QUESTION_BASE_DIR . $tbl_level_dir[$level_id-1] . '/' . $tbl_cate_dir[$cate_id-1] . '/';
	if ($cate_id == 1) {
		$fname	= $path . sprintf("%04d.gfs", $no);
	} else {
		$fname	= $path . sprintf("%04d.gf5", $no);
	}
	$ary_log[]	= $fname;
	if (!file_exists($fname)) return FALSE;
	
	$text	= @file_get_contents($fname);
	if ($text === FALSE) {
		return FALSE;
	}
	$text	= mb_convert_encoding($text, 'UTF-8', 'SJIS');
	$text	= cnvCRLF($text);
	$text	= explode("\r\n", $text);

	$q_idx_board_type	= 0;
	$q_idx_first_color	= 1;
	$q_idx_detail		= 2;
	$q_idx_answer_no	= -1;
	$q_idx_first_black	= 3;
	$q_idx_first_white	= 4;
	$q_idx_first_mark	= 5;
	$q_idx_route_max	= 6;
	$q_idx_route_start	= 7;
	$tbl_board_type	= array(
		1	=>	1,
		2	=>	2,
		3	=>	3,
		4	=>	4,
		5	=>	5,
		8	=>	1,
		9	=>	2,
		10	=>	3,
		11	=>	4,
		12	=>	5,
	);
	if ($cate_id == 1) {
		$q_idx_answer_no	= 3;
		$q_idx_first_black	= 4;
		$q_idx_first_white	= 5;
		$q_idx_first_mark	= 6;
		$q_idx_route_max	= 7;
		$q_idx_route_start	= 8;

		$answer_no		= $text[$q_idx_answer_no];
	} else {
		$answer_no		= -1;
	}

	$board_type		= $tbl_board_type[$text[$q_idx_board_type]];
	$first_color	= $text[$q_idx_first_color];
	$detail			= $text[$q_idx_detail];

	$tmp0	= array();
	$tmp1	= explode(',', $text[$q_idx_first_black]);
	for ($i=0; $i < count($tmp1)-1; $i++) {	// 末尾は「999」のはずなので除去
		$tmp0[]	= $tmp1[$i];
	}
	$black_stone	= $tmp0;

	$tmp0	= array();
	$tmp1	= explode(',', $text[$q_idx_first_white]);
	for ($i=0; $i < count($tmp1)-1; $i++) {	// 末尾は「999」のはずなので除去
		$tmp0[]	= $tmp1[$i];
	}
	$white_stone	= $tmp0;

	$tmp0	= array();
	$tmp1	= explode(':', $text[$q_idx_first_mark]);
	for ($i=0; $i < count($tmp1)-1; $i++) {	// 末尾は「999」のはずなので除去
		$tmp0[]	= $tmp1[$i];
	}
	$mark_stone		= $tmp0;


	$question	= array();
	$question[Q_IDX_CATEGORY]		= $cate_id;
	
	if (($mode == PAGE_D1 || $mode == PAGE_D2) && $quiz_idx == $idx) {
		$question[Q_IDX_BOARD_TYPE]		= $board_type;
		$question[Q_IDX_FIRST_COLOR]	= $first_color;
		$question[Q_IDX_DETAIL]			= $detail;
		$question[Q_IDX_FIRST_BLACK]	= $black_stone;
		$question[Q_IDX_FIRST_WHITE]	= $white_stone;
		$question[Q_IDX_FIRST_MARK]		= $mark_stone;
	}

	$route	= array();
	if ($mode == PAGE_D2 && $quiz_idx == $idx) {
		$question[Q_IDX_ANSWER_NO]		= $answer_no;

		for ($j=$q_idx_route_start; $j < count($text); $j += 3) {
		
			if ($text[$j + 0] == '') break;
		
			$r_stone	= array();
			$r_mark		= array();
			$r_detail	= '';
			$r_odd		= false;
			
			$tmp0	= array();
			$tmp1	= explode(',', $text[$j + 0]);
			for ($i=0; $i < count($tmp1)-1; $i++) {	// 末尾は「999」のはずなので除去
				if ($tmp1[$i] == 777) {
					$r_odd	= true;
					break;
				}
				$tmp0[]	= $tmp1[$i];
			}
			$r_stone	= $tmp0;

			$tmp0	= array();
			$tmp1	= explode(':', $text[$j + 1]);
			for ($i=0; $i < count($tmp1)-1; $i++) {	// 末尾は「999」のはずなので除去
				$tmp0[]	= $tmp1[$i];
			}
			$r_mark		= $tmp0;

			$r_detail	= $text[$j + 2];

			$tmp_route[Q_R_IDX_PATH]	= $r_stone;
			$tmp_route[Q_R_IDX_MARK]	= $r_mark;
			$tmp_route[Q_R_IDX_DETAIL]	= $r_detail;
			$tmp_route[Q_R_IDX_ODD]		= $r_odd;
			$route[]	= $tmp_route;
		}
		$question[Q_IDX_ROUTE]			= $route;
	}
	$ary_log[]	= $question;

	return $question;
}


?>