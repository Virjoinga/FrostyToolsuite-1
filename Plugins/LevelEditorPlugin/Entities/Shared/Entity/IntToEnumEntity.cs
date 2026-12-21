using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "IntToEnumEntityData")]
	public class IntToEnumEntity : ExplicitEnumTypeLogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => $"IntToEnum";
		public override dynamic Realm => Data.Realm;
        public override IEnumerable<ConnectionDesc> Properties
        {
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("In", Direction.In),
				new ConnectionDesc("Out", Direction.Out)
			};
		}
		public override IEnumerable<string> HeaderRows
		{
			get
			{
				List<string> outHeaderRows = new List<string>();
				if (enumType != null)
				{
					outHeaderRows.Add(enumType.Name);
				}
				return outHeaderRows;
			}
		}

		public IntToEnumEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
