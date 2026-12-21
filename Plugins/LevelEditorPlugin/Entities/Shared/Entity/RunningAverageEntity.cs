using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "RunningAverageEntityData")]
	public class RunningAverageEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "RunningAverage";
		public override dynamic Realm => Data.Realm;

		public RunningAverageEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

