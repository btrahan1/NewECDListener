using System;

namespace RadiantSync
{
	public class Operator : TableModel
	{
		public decimal operator_id;
		public string first_name;
		public string last_name;
		public string middle_initial;
		public string operator_name;
		public string handle_name;
		public int password;
		public int? operator_active;
	}

	public class POS_Shift : TableModel
	{
		public DateTime business_date;
		public decimal operator_id;
		public int shift_number;
		public int last_terminal_node;
		public DateTime? shift_open_time;
		public DateTime? shift_close_time;
		public string shift_status;
		public int drawer_number;
	}

	public class POS_Business_Day : TableModel
	{
		public DateTime business_date;
		public string day_status;
		public DateTime? open_time;
		public DateTime? close_time;
		public DateTime? open_request_time;
		public DateTime? close_request_time;
		public int new_data_after_close;
		public DateTime? site_close_time;
		public string site_day_status;
		public decimal site_closed_by_user;
		public int last_modified_user_id;
		public DateTime last_modified_timestamp;
	}

	public class POS_Transaction : TableModel
	{
		public int tran_sequence_number;
		public int event_id;
		public int terminal_id;
		public decimal operator_id;
		public int status;
		public int update_revision;
		public int operator_shift_id;
		public DateTime end_time;
		public byte[] tran_xml_compressed;
		public int completed_pump;
		public decimal tran_total;
		public DateTime last_modified_timestamp;
		public string tran_xml;
		public int site_status;
		public int invoice_status;
	}

	public class Tender : TableModel
	{
		public string external_id;
		public decimal tender_type_id;
		public string description;
		public decimal tender_id;
	}
}
