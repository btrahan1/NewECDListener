using System;
using System.Reflection;

namespace RadiantSync
{
	public class TableModel
	{
		public object this[string propertyName]
		{
			get
			{
				// probably faster without reflection:
				// like:  return Properties.Settings.Default.PropertyValues[propertyName] 
				// instead of the following
				Type myType = this.GetType();
				FieldInfo myPropInfo = myType.GetField(propertyName);
				return myPropInfo.GetValue(this);
			}
			set
			{
				Type myType = this.GetType();
				FieldInfo myPropInfo = myType.GetField(propertyName);
				myPropInfo.SetValue(this, value);

			}

		}
	}
}
