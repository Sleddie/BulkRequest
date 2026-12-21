select
	'[db]' DataBase,
	p1.val_prm UserGuid,
	ch.balance - (ch.sum_real + ch.reval + ch.real_charge) CurrentDebt,
	a.paycode PayCode,
	b.name Block
from [l]_charge_[y:yy].charge_[m:MM] ch
left join [l]_data.apts a on a.nzp_apt=ch.nzp_apt
left join [l]_data.prm p
	on ch.nzp_apt=p.nzp
	and p.nzp_prm=111
	and p.is_actual=1
	and now() between p.dat_s and p.dat_po
left join [l]_data.prm_1 p1
	on a.nzp_apt=p1.nzp
	and p1.nzp_prm=1111
	and p1.is_actual=1
	and now() between p1.dat_s and p1.dat_po
left join [l]_data.prm_2 p2
	ON a.nzp_house=p2.nzp
	and p2.nzp_prm=2222
	and p2.is_actual=1
	and now() between p2.dat_s and p2.dat_po
left join [k]_data.s_region r ON r.nzp_region=p2.val_prm::int
left join [k]_data.s_block b ON b.nzp_block=r.nzp_block
where
p.val_prm='1'
and ch.dat_charge is null
and ch.balance - (ch.sum_real + ch.reval + ch.real_charge) > 0
