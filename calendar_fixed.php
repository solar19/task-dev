<?php
/**
 * www.onlinewebsite.ir
 * +989351216463 - Telegram - WhatsApp
 * web6463@gmail.com
 * @var \App\View\AppView $this
 * @var \App\Model\Entity\Doctor[]|\Cake\Collection\CollectionInterface $doctors
 */
$this->assign('title', __('تقویم درمانگر'));
$this->start('actions');?>
<?php $this->end();?>
<?php 
// echo $first_day->dayOfWeek;
?>
    <div class="alert alert-info">
    	<span class="font-weight-bold">راهنما: </span>
    	نوبت های رزرو شده به رنگ سبز و نوبت های لغو شده به رنگ قرمز نمایش داده می شود.
    	 <br />
    	برای مشاهده اطلاعات هر نوبت روی آن کلیک کنید.
    </div>
<div class="mb-5">
    <div class="mb-3">
    	<div class="row">
    		<div class="col">
		        <h5 class="m-0 font-weight-bold">
		        	<?= sprintf('%s %s', $this->App->persian_month($m_name), $today->i18nFormat('YYYY')) ?>
		        </h5>    			
    		</div>
    		<div class="col text-right">
    			<?=$this->Html->link('<i class="fas fa-angle-right"></i>', ['action' => 'index', ($num !=1)?$num -1:''], ['class' => 'btn btn-secondary btn-sm', 'escape' => false])?>
    			<?=$this->Html->link('<i class="fas fa-angle-left"></i>', ['action' => 'index', ($num !=-1)?$num + 1:''], ['class' => 'btn btn-primary btn-sm', 'escape' => false])?>
    		</div>
    	</div>
    </div>
    <div class="ooo">
		<div class="row hide-on-sm">
			<?php foreach ($w_names as $key => $value) {
				echo '<div class="col-sm text-center bg-secondary text-white font-weight-bold pt-3 pb-3">'.$value.'</div>';
			}?>
		</div>
		<div class="row border-bottom border-left">
		<?php
		$color        = ['1' => 'primary', '2' => 'success','5' => 'success', '7' => 'success', '3' => 'danger','6' => 'danger','4'=>'info','8' => 'danger','9' => 'danger'];
		$dayOfWeekFor = $first_day->dayOfWeek;
		
		// ذخیره اول ماه برای محاسبات بعدی
		$first_day_copy = clone $first_day;
		
		// محاسبه تعداد روزهای ماه قبل که باید نمایش داده شوند
		// در تقویم شمسی، شنبه = 0، یکشنبه = 1، ... جمعه = 6
		// اگر اول ماه شنبه باشد (0)، نیازی به نمایش روزهای قبل نیست
		// اگر اول ماه یکشنبه باشد (1)، باید 1 روز از ماه قبل نمایش داده شود
		// و به همین ترتیب...
		if ($dayOfWeekFor > 0) {
			// محاسبه روزهای ماه قبل
			for ($i = $dayOfWeekFor - 1; $i >= 0; $i--) {
				$prev_day = clone $first_day_copy;
				$prev_day = $prev_day->modify('-' . ($i + 1) . ' days');
				$prev_day_dd = $prev_day->i18nFormat('dd', null, 'en-IR@calendar=persian');
				echo '<div class="col-sm hide-on-sm pt-1 pb-1 text-center border-top border-right text-muted">' . $prev_day_dd . '</div>';
			}
		}
		
		$day_row = 7;
		// شروع از اول ماه
		$current_day = clone $first_day_copy;
		
		for ($i = 0; $i <= $month_days; $i++) {
			$day_row--;
			$dd  = $current_day->i18nFormat('dd', null, 'en-IR@calendar=persian');
			$ymd = $current_day->i18nFormat('YYYY-MM-dd', null, 'en-IR@calendar=persian');
			
			if ($current_day->i18nFormat('MM', null, 'en-IR@calendar=persian') == $m_name) {
				echo '<div class="col-sm pt-3 pb-3 border-top border-right text-center bg-light" '.(($today_day->format('Y-m-d') == $current_day->format('Y-m-d'))?' style="background-color : #ccedd7 !important"':' ').'>';
				echo '<h5 class="text-info">'.$this->Html->link(h($dd), ['controller' => 'Interviews', 'action' => 'index','?' => ['datename'=>$current_day->format('Y-m-d')]]).'</h5>';
				if (isset($calender[$ymd])) {
					foreach ($calender[$ymd] as $interview) {
						echo $this->Html->link(sprintf("%s %s", $interview->start_time, $interview->end_time), ['controller' => 'Interviews', 'action' => 'view', $interview->id], ['class' => sprintf('badge badge-%s m-1 d-block', $color[$interview->interview_status]), 'title' => $this->App->interview_status_text($interview)]);
					}
				}
				echo '</div>';
				
				if($current_day->isFriday()) { 
					echo '</div><div class="row border-bottom border-left">';
					$day_row = 7;
				}
			} else {
				// اگر روز از ماه بعد باشد، نمایش به صورت کم رنگ
				echo '<div class="col-sm hide-on-sm pt-1 pb-1 text-center border-top border-right text-muted">' . $dd . '</div>';
				
				if($current_day->isFriday()) { 
					echo '</div><div class="row border-bottom border-left">';
					$day_row = 7;
				}
			}
			
			$current_day = $current_day->modify('+1 days');
		}
		
		// پر کردن روزهای باقی مانده در آخر هفته
		if($day_row < 6){
			for ($i=0; $i <= $day_row; $i++) { 
				echo '<div class="col-sm hide-on-sm pt-1 pb-1 text-center border-top border-right text-muted"></div>';
			}
		}
		?>
		</div>
        <div class="row hide-on-sm">
			<?php foreach ($w_names as $key => $value) {
				echo '<div class="col-sm text-center bg-secondary text-white font-weight-bold pt-3 pb-3">'.$value.'</div>';
			}?>
        </div>
	</div>
</div>
