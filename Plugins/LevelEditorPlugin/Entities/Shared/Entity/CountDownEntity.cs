using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "CountDownEntityData")]
	public class CountDownEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CountDown";
		public override dynamic Realm => Data.Realm;

		public CountDownEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

