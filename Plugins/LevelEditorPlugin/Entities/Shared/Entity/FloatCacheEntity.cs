using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "FloatCacheEntityData")]
	public class FloatCacheEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "FloatCache";
		public override dynamic Realm => Data.Realm;

		public FloatCacheEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

