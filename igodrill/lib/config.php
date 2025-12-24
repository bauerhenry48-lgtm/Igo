<?php
// --------------------------------------------------------------------------------
// 環境情報
// --------------------------------------------------------------------------------
// 実行ファイルのパス
define('BASE_DIR',						dirname(dirname(__FILE__)) . '/');

define('AU_URL',						'http://pass.auone.jp/');
define('SERIAL_URL',					's/serial/');
define('CAMPAIGN_URL',					'http://www.silverstar.co.jp/ausmart/info/');

define('FNAME_DEBUG_NOW_TIME',			BASE_DIR . 'quizdata/' . 'debug_now_time.dat');
define('FNAME_DEBUG_USER_BACKNUMBER',	BASE_DIR . 'quizdata/' . 'debug_user_backnumber.dat');


// --------------------------------------------------------------------------------
// デバッグ設定
// --------------------------------------------------------------------------------
// デバッグ無し
/**
define('DEBUG',							false);
ini_set('display_errors',				'0'); 			// エラーを表示しない
//*/

// デバッグ有り
//**
define('DEBUG',							true);							// ログを出力
define('LOG_DIR',						BASE_DIR . 'lib/log/');			// ログ出力用ディレクトリ
ini_set('display_errors',				'1'); 							// エラーを表示する
ini_set('error_reporting',				E_STRICT); 						// エラー表示設定
//*/

// --------------------------------------------------------------------------------
// 各種定数
// --------------------------------------------------------------------------------
define('SESSION_PREFIX',				'ssj_igo_drill');

// クイズデータのファイル・パス
define('FNAME_PUBLISH_DATA',			BASE_DIR . 'quizdata/' . 'publish_data.dat');
define('FNAME_VOL_DATA',				BASE_DIR . 'quizdata/' . 'vol_%s.dat');
define('QUESTION_BASE_DIR',				BASE_DIR . 'quizdata/');

// HTMLファイルのパス
define('HTML_BASE_DIR',					BASE_DIR . 'assets/');

// 問題データの変換文字列
define('HTML_REPLACE_STR',				'<script src="./js/quizdata.js"></script>');

// 例外エラー発生時の出力
define('ERROR_HTML',					'<html><title>銀星囲碁ドリル</title><body>想定外のエラーが発生しました。・・・</body></html>');

// --------------------------------------------------------------------------------
// 問題データ変換
// --------------------------------------------------------------------------------
// 問題データのインデックス
define('Q_IDX_CATEGORY',				0);
define('Q_IDX_BOARD_TYPE',				1);
define('Q_IDX_FIRST_COLOR',				2);
define('Q_IDX_DETAIL',					3);
define('Q_IDX_FIRST_BLACK',				4);
define('Q_IDX_FIRST_WHITE',				5);
define('Q_IDX_FIRST_MARK',				6);
define('Q_IDX_ANSWER_NO',				7);
define('Q_IDX_ROUTE',					8);

// 問題データのルートのインデックス
define('Q_R_IDX_PATH',					0);
define('Q_R_IDX_MARK',					1);
define('Q_R_IDX_DETAIL',				2);
define('Q_R_IDX_ODD',					3);

define('PAGE_AU',			'au');
define('PAGE_A1',			'a1');
define('PAGE_B1',			'b1');
define('PAGE_C1',			'c1');
define('PAGE_C2',			'c2');
define('PAGE_D1',			'd1');
define('PAGE_D2',			'd2');
define('PAGE_E1',			'help');
define('PAGE_F1',			'serial');
define('PAGE_CAMPAIGN',		'campaign');

?>