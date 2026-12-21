using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DateTimeEntityData")]
	public class DateTimeEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DateTime";
		public override dynamic Realm => Data.Realm;

		public DateTimeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

